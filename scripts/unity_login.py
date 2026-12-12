#!/usr/bin/env python3
"""用 Unity ID 邮箱/密码/短信验证码登录，把 .alf 换成 .ulf。
只处理登录 + 上传 + 选 Personal + 下载，会话存 data-dir 供后续复用。
"""
import os, sys, re, time, pathlib
from playwright.sync_api import sync_playwright, TimeoutError as PWTimeout

EMAIL = os.environ["UNITY_EMAIL"]
PASSWORD = os.environ["UNITY_PASSWORD"]
CODE = os.environ.get("UNITY_LOGIN_CODE", "").strip()
TOTP = os.environ.get("UNITY_TOTP", "").strip()
ALF = os.environ["UNITY_ALF"]
OUT = os.environ.get("UNITY_OUTPUT", "/out")
DATA = os.environ.get("UNITY_DATA_DIR", "/chrome-data")
RESEND = os.environ.get("UNITY_RESEND", "") == "1"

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
            if loc.count() and loc.is_visible(timeout=1500):
                loc.click(timeout=timeout)
                return s
        except Exception:
            continue
    return None


def fill_any(page, sels, value, timeout=8000):
    for s in sels:
        try:
            loc = page.locator(s).first
            if loc.count() and loc.is_visible(timeout=1500):
                loc.fill(value, timeout=timeout)
                return s
        except Exception:
            continue
    return None


def dismiss_cookies(page):
    click_any(page, [
        "button:has-text('Accept Cookies')",
        "button:has-text('Accept all')",
        "#onetrust-accept-btn-handler",
        "button:has-text('Reject All')",
    ], timeout=3000)


def main():
    with sync_playwright() as p:
        ctx = p.chromium.launch_persistent_context(
            DATA,
            headless=True,
            args=["--no-sandbox", "--disable-setuid-sandbox", "--disable-dev-shm-usage"],
            viewport={"width": 1280, "height": 900},
            accept_downloads=True,
        )
        page = ctx.pages[0] if ctx.pages else ctx.new_page()
        page.set_default_timeout(15000)

        log("打开手动激活页")
        page.goto("https://license.unity3d.com/manual", wait_until="domcontentloaded", timeout=60000)
        dismiss_cookies(page)
        snap(page, "01-start.png")

        # 若已有会话，直接到上传页
        if page.locator("input[type=file]").count():
            log("会话复用，跳过登录")
        else:
            # email-first：先邮箱
            log("填邮箱")
            if not fill_any(page, ["input[name=email]", "input[type=email]", "#email"], EMAIL):
                log("!! 未找到邮箱输入框"); snap(page, "err-no-email.png"); return 2
            click_any(page, ["button[type=submit]", "button:has-text('Continue')", "button:has-text('Next')"])
            page.wait_for_timeout(1500)
            dismiss_cookies(page)

            log("填密码")
            if not fill_any(page, ["input[name=password]", "input[type=password]", "#password"], PASSWORD):
                log("!! 未找到密码输入框"); snap(page, "err-no-password.png"); return 2
            click_any(page, ["button[type=submit]", "button:has-text('Continue')", "button:has-text('Log in')", "button:has-text('Sign in')"])
            page.wait_for_timeout(2500)
            dismiss_cookies(page)
            snap(page, "02-after-password.png")

            # 安全校验页
            if "tfa" in page.url or page.locator("input[name=code]").count() or page.locator("input[autocomplete=one-time-code]").count():
                txt = page.inner_text("body")[:400].replace("\n", " ")
                log("安全校验页:", txt)
                if RESEND:
                    click_any(page, ["a:has-text('Resend authentication code')", "button:has-text('Resend')"])
                    log("已点重发，新短信稍后到")
                    return 3
                code = CODE
                if not code and TOTP:
                    import base64, hmac, hashlib, struct
                    key = base64.b32decode(TOTP + "=" * ((8 - len(TOTP) % 8) % 8))
                    t = int(time.time()) // 30
                    h = hmac.new(key, struct.pack(">Q", t), hashlib.sha1).digest()
                    o = h[19] & 15
                    code = "%06d" % ((struct.unpack(">I", h[o:o + 4])[0] & 0x7FFFFFFF) % 1000000)
                    log("由 TOTP 种子算出验证码")
                if not code:
                    log("!! 需要短信验证码（UNITY_LOGIN_CODE）或恢复码")
                    snap(page, "err-need-code.png")
                    return 3
                log("填验证码")
                if not fill_any(page, ["input[name=code]", "input[autocomplete=one-time-code]", "#code"], str(code)):
                    log("!! 未找到验证码输入框"); snap(page, "err-no-code-input.png"); return 2
                # 记住设备 30 天
                try:
                    cb = page.locator("input[type=checkbox][aria-label*='Remember this device']").first
                    if cb.count() and not cb.is_checked():
                        cb.check(timeout=3000)
                        log("已勾选记住设备 30 天")
                except Exception:
                    pass
                click_any(page, ["button[type=submit]", "button:has-text('Continue')", "button:has-text('Verify')"])
                page.wait_for_timeout(3000)
                dismiss_cookies(page)
                snap(page, "03-after-code.png")

        # 回到 manual 页，上传 .alf
        if "license.unity3d.com" not in page.url:
            page.goto("https://license.unity3d.com/manual", wait_until="domcontentloaded", timeout=60000)
            dismiss_cookies(page)
        log("上传 .alf")
        try:
            page.locator("input[type=file]").first.set_input_files(ALF, timeout=20000)
        except Exception as e:
            log("!! 上传失败", str(e)[:200]); snap(page, "err-upload.png"); return 2
        page.wait_for_timeout(1500)
        click_any(page, ["button:has-text('Next')", "input[type=submit][value*=Next]", "button[type=submit]"])
        page.wait_for_timeout(2500)
        dismiss_cookies(page)
        snap(page, "04-after-upload.png")

        # 选 Personal（常被 display:none 隐藏）
        log("选 Personal")
        page.evaluate("""() => {
          document.querySelectorAll('.option-personal, [class*=personal], [data-option=personal]').forEach(e => {
            e.style.display = ''; e.style.visibility = ''; e.classList.remove('hidden');
          });
        }""")
        hit = click_any(page, [
            ".option-personal", "[class*=option-personal]",
            "label:has-text('Personal')", "div:has-text('Unity Personal')",
            "input[value*=ersonal]", "input[type=radio][value*=ersonal]",
        ], timeout=5000)
        log("Personal 命中:", hit)
        if not hit:
            # 打印所有可点选项，便于下轮修正
            opts = page.locator("input[type=radio], .option, [role=radio]").all_inner_texts()
            log("页面选项:", [o[:80] for o in opts][:20])
        click_any(page, ["button:has-text('Next')", "button[type=submit]", "button:has-text('Continue')"])
        page.wait_for_timeout(2500)
        dismiss_cookies(page)
        snap(page, "05-after-license-type.png")

        # 下载 .ulf
        log("下载 .ulf")
        try:
            with page.expect_download(timeout=30000) as di:
                click_any(page, [
                    "a:has-text('Download license file')",
                    "button:has-text('Download license file')",
                    "a[href*=ulf]", "a:has-text('Download')",
                ], timeout=10000)
            d = di.value
            dest = os.path.join(OUT, "unity.ulf")
            d.save_as(dest)
            log("拿到许可证:", dest, os.path.getsize(dest), "字节")
        except Exception as e:
            log("!! 下载失败", str(e)[:200]); snap(page, "err-download.png")
            html = page.content()
            open(os.path.join(OUT, "error.html"), "w", encoding="utf-8").write(html)
            return 2

        ctx.close()
        return 0


if __name__ == "__main__":
    sys.exit(main())
