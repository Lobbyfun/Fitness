(function () {
    const ACCENTS = {
        lime:   { hex: "#a3e635", rgb: "163, 230, 53" },
        cyan:   { hex: "#00e5ff", rgb: "0, 229, 255" },
        orange: { hex: "#ff8a3d", rgb: "255, 138, 61" },
        purple: { hex: "#a855f7", rgb: "168, 85, 247" },
        pink:   { hex: "#f43f8e", rgb: "244, 63, 142" }
    };

    window.KallpaTheme = {
        getAccent() {
            const key = localStorage.getItem("kg_accent") || "lime";
            return { key, ...(ACCENTS[key] || ACCENTS.lime) };
        },
        apply(key) {
            const data = ACCENTS[key] || ACCENTS.lime;
            const root = document.documentElement.style;
            root.setProperty("--cc-accent", data.hex);
            root.setProperty("--cc-accent-rgb", data.rgb);
            root.setProperty("--bs-info", data.hex);
            root.setProperty("--bs-info-rgb", data.rgb);
            localStorage.setItem("kg_accent", key);

            document.querySelectorAll(".accent-dot").forEach((btn) => {
                btn.classList.toggle("is-active", btn.dataset.accent === key);
            });

            window.dispatchEvent(new CustomEvent("cc:accent-changed", { detail: { key, ...data } }));
        }
    };

    const current = window.KallpaTheme.getAccent();
    window.KallpaTheme.apply(current.key);

    document.querySelectorAll(".accent-dot").forEach((btn) => {
        btn.addEventListener("click", (e) => {
            e.preventDefault();
            e.stopPropagation();
            window.KallpaTheme.apply(btn.dataset.accent);
        });
    });

    const clockEl = document.getElementById("ccLiveClock");
    if (clockEl) {
        const tick = () => {
            clockEl.textContent = new Date().toLocaleTimeString("es-PE", {
                hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: false
            });
        };
        tick();
        setInterval(tick, 1000);
    }

    if (typeof gsap !== "undefined") {
        const reveals = document.querySelectorAll(".cc-reveal");
        if (reveals.length > 0) {
            gsap.from(reveals, {
                y: 12, opacity: 0, duration: 0.38, stagger: 0.045,
                ease: "power2.out", clearProps: "transform,opacity"
            });
        }

        document.querySelectorAll("[data-cc-count]").forEach((el) => {
            const target = parseFloat(el.dataset.ccCount || "0");
            const decimals = parseInt(el.dataset.ccDecimals || "0", 10);
            const prefix = el.dataset.ccPrefix || "";
            const obj = { val: 0 };
            gsap.to(obj, {
                val: target, duration: 0.75, ease: "power2.out",
                onUpdate: () => {
                    el.textContent = prefix + obj.val.toLocaleString("en-US", {
                        minimumFractionDigits: decimals, maximumFractionDigits: decimals
                    });
                }
            });
        });
    }
})();
