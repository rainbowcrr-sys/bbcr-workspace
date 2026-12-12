#!/usr/bin/env python3
"""Unity ID 登录（邮箱/密码/短信 6 位码）→ 上传 .alf → 选 Personal → 下载 .ulf。
WAIT 模式：到安全校验页先在私有中转仓写 WAIT_N 标记，再轮询 6 位码；
码过期则自动重发短信、写 WAIT_N+1、继续等，全程同一次 run 不中断。
"""
import os, sys, re, time, pathlib, struct, hmac, hashlib, base64, json, urllib.request, urllib.error
from playwright.sync_api import sync_playwright

EMAIL = os.environ["UNITY_EMAIL"]
PASSWORD = os.environ["UNITY_PASSWORD"]
CODE = os.environ.get("UNITY_LOGIN_CODE", "").strip()
TOTP = os.environ.get("UNITY_TOTP", "").strip()
ALF = os.environ["UNITY_ALF"]
OUT = os.environ.get("UNITY_OUTPUT", "/out")
DATA = os.environ.get("UNITY_DATA_DIR", "/chrome-data")
RESEND = os.environ.get("UNITY_RESEND", "") == "1"
WAIT = os.environ.get("UNITY_WAIT_CODE", "") == "1"
POLL_TOKEN = os.environ.get("CODE_POLL_TOKEN", "")
POLL_REPO = "rainbowcrr-sys/bbcr-build-cache"
CODE_URL = f"https://api.github.com/repos/{POLL_REPO}/contents/login-code.txt"
STAGE_URL = f"https://api.github.com/repos/{POLL_REPO}/contents/login-stage.txt"
MANUAL = "https://license.unity3d.com/manual"

pathlib.Path(OUT).mkdir(parents=True, exist_ok=True)
pathlib.Path(DATA).mkdir(parents=True, exist_ok=True)


def log(*a):
    print(f"[{time.strftime('%H:%M:%S')}]", *a, flush=True)


def gh(method, url, data=None):
    hdr = {"Authorization": "Bearer " + POLL_TOKEN, "User-Agent": "bbcr",
           "Accept": "application/vnd.github+json", "Content-Type": "application/json"}
    r = urllib.request.Request(url, data=json.dumps(data).encode() if data is not None else None,
                               headers=hdr, method=method)
    return json.load(urllib.request.urlopen(r, timeout=25))


def clear(url):
    try:
        o = gh("GET", url)
        gh("DELETE", url, {"message": "clear", "sha": o["sha"], "branch": "main"})
    except Exception:
        pass


def put_text(url, text, msg):
    clear(url)
    try:
        gh("PUT", url, {"message": msg, "content": base64.b64encode(text.encode()).decode(),
                        "branch": "main"})
    except Exception as e:
        log("写中转标记失败", str(e)[:80])


def snap(page, name):
    try:
        page.screenshot(path=os.path.join(OUT, name), full_page=True)
    except Exception:
        pass


def click_any(page, sels, timeout=8000):
    for s in sels:
        try:
            loc = page.locator(s).first
            if loc.count() and loc.is_visible(timeout=1200):
                loc.click(timeout=timeout)
                return s
        except Exception:
            continue
    return None


def fill_any(page, sels, value, timeout=8000):
    for s in sels:
        try:
            loc = page.locator(s).first
            if loc.count() and loc.is_visible(timeout=1200):
                loc.fill(value, timeout=timeout)
                return s
        except Exception:
            continue
    return None


def dismiss_cookies(page):
    click_any(page, [
        "button:has-text('Accept Cookies')", "button:has-text('Accept all')",
        "#onetrust-accept-btn-handler", "button:has-text('Reject All')",
    ], timeout=2500)


def on_login(page):
    u = page.url.lower()
    return ("login.unity.com" in u or "id.unity.com" in u
            or page.locator("input[name=email]").count() > 0)


def tfa_page(page):
    return ("tfa" in page.url.lower() or page.locator("input[name=code]").count() > 0
            or page.locator("input[autocomplete=one-time-code]").count() > 0)


def totp_code(key):
    k = base64.b32decode(key + "=" * ((8 - len(key) % 8) % 8))
    h = hmac.new(k, struct.pack(">Q", int(time.time()) // 30), hashlib.sha1).digest()
    o = h[19] & 15
    return "%06d" % ((struct.unpack(">I", h[o:o + 4])[0] & 0x7FFFFFFF) % 1000000)


def poll_code(round_no, timeout_sec=900):
    """写 WAIT_N 标记，轮询中转仓拿 6 位码，拿到即删除并消费。日志不打印码。"""
    put_text(STAGE_URL, f"WAIT_{round_no}", f"stage WAIT_{round_no}")
    log(f"第 {round_no} 轮：新短信已发，等待验证码注入（最多 {timeout_sec // 60} 分钟）")
    deadline = time.time() + timeout_sec
    while time.time() < deadline:
        try:
            o = gh("GET", CODE_URL)
            c = base64.b64decode(o["content"]).decode().strip()
            if c and len(c) <= 128 and not c.startswith("WAIT_"):
                log("拿到码，继续")
                try:
                    gh("DELETE", CODE_URL, {"message": "consume login code",
                                            "sha": o["sha"], "branch": "main"})
                    log("中转码文件已清理")
                except Exception as e:
                    log("清理失败（不影响）", str(e)[:80])
                return c
        except Exception:
            pass
        time.sleep(4)
    log("!! 等码超时")
    return ""


def do_login(page):
    log("登录：填邮箱")
    dismiss_cookies(page)
    if not fill_any(page, ["input[name=email]", "input[type=email]", "#email"], EMAIL):
        log("!! 找不到邮箱框", page.url); snap(page, "err-no-email.png"); return 2
    click_any(page, ["button[type=submit]", "button:has-text('Continue')"])
    page.wait_for_timeout(1800)
    dismiss_cookies(page)

    log("登录：填密码")
    if not fill_any(page, ["input[name=password]", "input[type=password]", "#password"], PASSWORD):
        log("!! 找不到密码框", page.url); snap(page, "err-no-password.png"); return 2
    click_any(page, ["button[type=submit]", "button:has-text('Continue')",
                     "button:has-text('Log in')", "button:has-text('Sign in')"])
    page.wait_for_timeout(2500)
    dismiss_cookies(page)
    snap(page, "02-after-password.png")

    if not tfa_page(page):
        log("未出现安全校验，当前页:", page.url)
        return 0

    log("安全校验:", re.sub(r"\s+", " ", page.inner_text("body"))[:330])

    if RESEND:
        hit = click_any(page, ["a:has-text('Resend authentication code')",
                               "button:has-text('Resend authentication code')",
                               "a:has-text('Resend')", "button:has-text('Resend')"])
        log("重发命中:", hit); snap(page, "03-resend.png")
        return 3

    # 最多 3 轮：码过期就自动重发短信，再等新码，同一次 run 不中断
    for rnd in range(1, 4):
        code = CODE if rnd == 1 else ""
        if not code and TOTP:
            code = totp_code(TOTP)
        if not code and WAIT:
            code = poll_code(rnd)
        if not code:
            log("!! 未拿到验证码"); snap(page, "err-need-code.png"); return 3

        log(f"第 {rnd} 轮填码")
        if not re.fullmatch(r"\d{6}", code):
            rh = click_any(page, ["a:has-text('Verify using recovery codes')",
                                  "button:has-text('Verify using recovery codes')",
                                  "a:has-text('recovery code')"], timeout=5000)
            log("恢复码入口命中:", rh)
            page.wait_for_timeout(1200)
        sels = ["input[name=code]", "input[autocomplete=one-time-code]", "#code",
                "input[name*=recovery]", "input[name*=verify]", "input[placeholder*=code]"]
        if not fill_any(page, sels, str(code)):
            log("!! 找不到验证码框"); snap(page, "err-no-code-input.png"); return 2
        try:
            cb = page.locator("input[type=checkbox][aria-label*='Remember this device']").first
            if cb.count() and not cb.is_checked():
                cb.check(timeout=2500); log("已勾选记住设备 30 天")
        except Exception:
            pass
        hit = click_any(page, ["button:has-text('Continue')", "button[type=submit]",
                               "button:has-text('Verify')", "button:has-text('Next')"])
        log("提交命中:", hit)
        page.wait_for_timeout(3200)
        dismiss_cookies(page)
        snap(page, f"03-after-code-r{rnd}.png")
        body = re.sub(r"\s+", " ", page.inner_text("body"))[:260]
        log(f"第 {rnd} 轮提交后 URL:", page.url, "页文本:", body)

        if not tfa_page(page):
            log("安全校验通过")
            # 清掉 WAIT 标记
            try: clear(STAGE_URL)
            except Exception: pass
            return 0

        log(f"!! 第 {rnd} 轮码未通过（多为过期），自动重发新短信")
        click_any(page, ["a:has-text('Resend authentication code')",
                         "button:has-text('Resend authentication code')",
                         "a:has-text('Resend')", "button:has-text('Resend')"])
        page.wait_for_timeout(1500)
        # 清掉可能残留的旧码，避免下一轮又拿到同一个
        try: clear(CODE_URL)
        except Exception: pass

    log("!! 三轮均未通过")
    return 3


def main():
    with sync_playwright() as p:
        ctx = p.chromium.launch_persistent_context(
            DATA, headless=True,
            args=["--no-sandbox", "--disable-setuid-sandbox", "--disable-dev-shm-usage"],
            viewport={"width": 1280, "height": 900}, accept_downloads=True)
        page = ctx.pages[0] if ctx.pages else ctx.new_page()
        page.set_default_timeout(15000)

        log("打开手动激活页")
        page.goto(MANUAL, wait_until="domcontentloaded", timeout=60000)
        page.wait_for_timeout(1500)
        dismiss_cookies(page)
        snap(page, "01-start.png")
        log("起始 URL:", page.url)

        if on_login(page):
            rc = do_login(page)
            if rc != 0:
                ctx.close(); return rc
            page.goto(MANUAL, wait_until="domcontentloaded", timeout=60000)
            page.wait_for_timeout(1200)
            dismiss_cookies(page)

        log("上传 .alf")
        try:
            page.locator("input[type=file]").first.set_input_files(ALF, timeout=20000)
        except Exception as e:
            log("!! 上传失败", str(e)[:180]); snap(page, "err-upload.png"); return 2
        page.wait_for_timeout(1500)
        click_any(page, ["button:has-text('Next')", "input[type=submit]", "button[type=submit]"])
        page.wait_for_timeout(2500)
        dismiss_cookies(page)
        snap(page, "04-after-upload.png")
        log("上传后 URL:", page.url)

        if on_login(page):
            log("上传后跳登录，补登录")
            rc = do_login(page)
            if rc != 0:
                ctx.close(); return rc
            page.goto(MANUAL, wait_until="domcontentloaded", timeout=60000)
            page.wait_for_timeout(1200)
            dismiss_cookies(page)
            try:
                page.locator("input[type=file]").first.set_input_files(ALF, timeout=20000)
                click_any(page, ["button:has-text('Next')", "button[type=submit]"])
                page.wait_for_timeout(2000)
            except Exception:
                pass
            snap(page, "04b-reupload.png")

        log("选 Personal")
        page.evaluate("""() => {
          document.querySelectorAll("[class*=personal],[id*=personal],[data-option*=personal]").forEach(e => {
            e.style.display=""; e.style.visibility=""; e.hidden=false; e.classList.remove("hidden");
          });
        }""")
        hit = click_any(page, [".option-personal", "[class*=option-personal]",
                               "label:has-text('Personal')", "input[value*=ersonal]",
                               "input[type=radio][value*=ersonal]"], timeout=4000)
        log("Personal 命中:", hit)
        log("当前页文本:", re.sub(r"\s+", " ", page.inner_text("body"))[:500])
        click_any(page, ["button:has-text('Next')", "button[type=submit]", "button:has-text('Continue')"])
        page.wait_for_timeout(2500)
        dismiss_cookies(page)
        snap(page, "05-after-license-type.png")
        log("选完 URL:", page.url, "文本:", re.sub(r"\s+", " ", page.inner_text("body"))[:350])

        log("下载 .ulf")
        try:
            with page.expect_download(timeout=30000) as di:
                h = click_any(page, ["a:has-text('Download license file')",
                                     "button:has-text('Download license file')",
                                     "a[href*=ulf]", "a:has-text('Download')"], timeout=8000)
                log("下载按钮命中:", h)
                if not h:
                    raise RuntimeError("页面无下载按钮")
            dest = os.path.join(OUT, "unity.ulf")
            di.value.save_as(dest)
            log("拿到许可证:", dest, os.path.getsize(dest), "字节")
        except Exception as e:
            log("!! 下载失败", str(e)[:200])
            open(os.path.join(OUT, "error.html"), "w", encoding="utf-8").write(page.content())
            snap(page, "err-download.png")
            ctx.close(); return 2

        ctx.close()
        return 0


if __name__ == "__main__":
    sys.exit(main())
