#!/usr/bin/env python3
"""工程静态校验：cs/meta 配对、GUID 引用命中。只读，不依赖 Unity。"""
import os, re

ROOT = "/project"


def main():
    metas = set()
    for r, d, fs in os.walk(ROOT):
        if ".git" in r or "ci-logs" in r:
            continue
        for f in fs:
            if f.endswith(".meta"):
                t = open(os.path.join(r, f), encoding="utf-8", errors="ignore").read(300)
                m = re.search(r"^guid:\s*([0-9a-fA-F]{32})", t, re.M)
                if m:
                    metas.add(m.group(1).lower())

    cs = []
    for r, d, fs in os.walk(os.path.join(ROOT, "Assets/Scripts")):
        for f in fs:
            if f.endswith(".cs"):
                cs.append(os.path.join(r, f))
    miss_meta = [p for p in cs if not os.path.exists(p + ".meta")]

    exts = ("unity", "prefab", "asset", "mat", "controller", "anim", "mixer", "shader")
    refs = set()
    miss_ref = []
    for r, d, fs in os.walk(os.path.join(ROOT, "Assets")):
        for f in fs:
            if f.rsplit(".", 1)[-1].lower() not in exts:
                continue
            p = os.path.join(r, f)
            try:
                t = open(p, encoding="utf-8", errors="ignore").read()
            except Exception:
                continue
            for g in re.findall(r"guid:\s*([0-9a-fA-F]{32})", t):
                refs.add(g.lower())
                if g.lower() not in metas:
                    miss_ref.append((p, g))

    print("meta guid 总数:", len(metas))
    print("cs 文件:", len(cs), "缺 .cs.meta:", len(miss_meta))
    for p in miss_meta[:5]:
        print("  MISSING_META", p)
    print("guid 引用种类:", len(refs), "未命中实例:", len(miss_ref))
    for p, g in miss_ref[:8]:
        print("  MISSING_GUID", g, p)


if __name__ == "__main__":
    main()
