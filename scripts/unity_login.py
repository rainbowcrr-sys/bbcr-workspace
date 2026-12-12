#!/usr/bin/env python3
"""Unity ID 登录（邮箱/密码/短信 6 位码）→ 上传 .alf → 选 Personal → 下载 .ulf。
会话存 UNITY_DATA_DIR，勾选「记住设备 30 天」后续可免登录。
"""
import os, sys, re, time, pathlib, struct, hmac, hashlib, base64
from playwright.sync_api import sync_playwright

EMAIL = os.environ["UNITY_EMAIL"]
PASSWORD = os.environ["UNITY_PASSWORD"]
CODE = os.environ.get("UNITY_LOGIN_CODE", "").strip()
TOTP = os.environ.get("UNITY_TOTP", "").strip()
ALF = os.environ["UNITY_ALF"]
OUT = os.environ.get("UNITY_OUTPUT", "/out")
DATA = os.environ.get("UNITY_DATA_DIR", "/chrome-data")
RESEND = os.environ.get("UNITY_RESEND", "") == "1"
MANUAL = "https://license.unity3d.com/manual"

pathlib.Path(OUT).mkdir(parents=True, exist_ok=True)
pathlib.Path(DATA).mkdir(parents=True, exist_ok=True)


def log(*a):
    print(f"[{time.strftime('%H:%M:%S')}]", *a, flush=True)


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


def totp_code(key):
    k = base64.b32decode(key + "=" * ((8 - len(key) % 8) % 8))
    h = hmac.new(k, struct.pack(">Q", int(time.time()) // 30), hashlib.sha1).digest()
    o = h[19] & 15
    return "%06d" % ((struct.unpack(">I", h[o:o + 4])[0] & 0x7FFFFFFF) % 1000000)


def do_login(page):
    """email-first → password → 安全校验。返回 0 成功 / 3 需要码 / 2 出错。"""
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

    is_tfa = ("tfa" in page.url.lower() or page.locator("input[name=code]").count() > 0
              or page.locator("input[autocomplete=one-time-code]").count() > 0)
    if not is_tfa:
        log("未出现安全校验，当前页:", page.url)
        return 0

    txt = re.sub(r"\s+", " ", page.inner_text("body"))[:350]
    log("安全校验:", txt)

    if RESEND:
        hit = click_any(page, [
            "a:has-text('Resend authentication code')",
            "button:has-text('Resend authentication code')",
            "a:has-text('Resend')", "button:has-text('Resend')",
        ])
        log("重发命中:", hit)
        snap(page, "03-resend.png")
        return 3

    code = CODE or (totp_code(TOTP) if TOTP else "")
    if not code:
        log("!! 需要短信验证码 UNITY_LOGIN_CODE 或恢复码")
        snap(page, "err-need-code.png")
        return 3

    log("填验证码")
    if not fill_any(page, ["input[name=code]", "input[autocomplete=one-time-code]", "#code"], str(code)):
        log("!! 找不到验证码框"); snap(page, "err-no-code-input.png"); return 2
    try:
        cb = page.locator("input[type=checkbox][aria-label*='Remember this device']").first
        if cb.count() and not cb.is_checked():
            cb.check(timeout=2500); log("已勾选记住设备 30 天")
    except Exception:
        pass
    click_any(page, ["button[type=submit]", "button:has-text('Continue')", "button:has-text('Verify')"])
    page.wait_for_timeout(3000)
    dismiss_cookies(page)
    snap(page, "03-after-code.png")
    log("过校验后:", page.url)
    if "tfa" in page.url.lower() or page.locator("input[name=code]").count() > 0:
        log("!! 验证码未通过（可能过期或输错）"); return 3
    return 0


def main():
    with sync_playwright() as p:
        ctx = p.chromium.launch_persistent_context(
            DATA, headless=True,
            args=["--no-sandbox", "--disable-setuid-sandbox", "--disable-dev-shm-usage"],
            viewport={"width": 1280, "height": 900}, accept_downloads=True)
        page = ctx.pages[0] if ctx.pages else ctx.new_page()
        page.set_default_timeout(15000)

        # resend 模式：直接去登录页触发短信
        if RESEND:
            page.goto(MANUAL, wait_until="domcontentloaded", timeout=60000)
            page.wait_for_timeout(1500)
            dismiss_cookies(page)
            snap(page, "01-start.png")
            log("重发模式起始 URL:", page.url)
            rc = do_login(page)
            ctx.close()
            return rc

        log("打开手动激活页")
        page.goto(MANUAL, wait_until="domcontentloaded", timeout=60000)
        page.wait_for_timeout(1200)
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

        # 上传后才要求登录的情况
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
            e.style.display=""; e.style.visibility=""; e.hidden=false;
            e.classList.remove("hidden");
          });
        }""")
        hit = click_any(page, [".option-personal", "[class*=option-personal]",
                               "label:has-text('Personal')", "input[value*=ersonal]",
                               "input[type=radio][value*=ersonal]"], timeout=4000)
        log("Personal 命中:", hit)
        body = re.sub(r"\s+", " ", page.inner_text("body"))[:500]
        log("当前页文本:", body)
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
