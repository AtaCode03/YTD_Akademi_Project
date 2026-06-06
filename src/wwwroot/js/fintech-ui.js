window.YTDFintech = (() => {
  const trMoney = new Intl.NumberFormat("tr-TR", {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  });

  const trCompact = new Intl.NumberFormat("tr-TR", {
    minimumFractionDigits: 0,
    maximumFractionDigits: 0
  });

  function money(value, digits = 2) {
    const formatter = digits === 0 ? trCompact : trMoney;
    return `${formatter.format(Number(value || 0))} TL`;
  }

  function percent(value) {
    const number = Number(value || 0);
    const sign = number >= 0 ? "+" : "";
    return `${sign}${number.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}%`;
  }

  function initials(value, fallback = "YT") {
    const normalized = String(value || fallback)
      .trim()
      .replace(/\s+/g, " ");
    const words = normalized.split(" ").filter(Boolean);
    if (words.length >= 2) {
      return `${words[0][0] || ""}${words[1][0] || ""}`.toLocaleUpperCase("tr-TR");
    }

    return normalized.slice(0, 2).toLocaleUpperCase("tr-TR") || fallback;
  }

  function showToast(message) {
    let toast = document.querySelector("[data-ft-toast]");
    if (!toast) {
      toast = document.createElement("div");
      toast.className = "ft-toast";
      toast.dataset.ftToast = "";
      document.body.appendChild(toast);
    }

    toast.textContent = message;
    toast.dataset.show = "true";
    clearTimeout(showToast._timer);
    showToast._timer = setTimeout(() => {
      toast.dataset.show = "false";
    }, 2800);
  }

  function drawAreaChart(canvas, values, options = {}) {
    if (!canvas || !Array.isArray(values) || values.length < 2) return;

    const context = canvas.getContext("2d");
    const rect = canvas.getBoundingClientRect();
    const ratio = window.devicePixelRatio || 1;
    const width = Math.max(320, Math.floor(rect.width || canvas.clientWidth || 640));
    const height = Math.max(180, Math.floor(rect.height || canvas.clientHeight || 250));

    canvas.width = Math.floor(width * ratio);
    canvas.height = Math.floor(height * ratio);
    context.setTransform(ratio, 0, 0, ratio, 0, 0);
    context.clearRect(0, 0, width, height);

    const padding = { top: 18, right: 12, bottom: 24, left: 12 };
    const min = Math.min(...values);
    const max = Math.max(...values);
    const spread = Math.max(1, max - min);
    const points = values.map((value, index) => {
      const x = padding.left + (index / (values.length - 1)) * (width - padding.left - padding.right);
      const y = padding.top + (1 - (value - min) / spread) * (height - padding.top - padding.bottom);
      return { x, y };
    });

    const isPositive = values[values.length - 1] >= values[0];
    const stroke = options.stroke || (isPositive ? "#00d084" : "#ff3b30");
    const gradient = context.createLinearGradient(0, padding.top, 0, height - padding.bottom);
    gradient.addColorStop(0, isPositive ? "rgba(0,208,132,0.30)" : "rgba(255,59,48,0.24)");
    gradient.addColorStop(1, "rgba(255,255,255,0)");

    context.lineWidth = 1;
    context.strokeStyle = "rgba(255,255,255,0.07)";
    for (let i = 0; i < 4; i += 1) {
      const y = padding.top + i * ((height - padding.top - padding.bottom) / 3);
      context.beginPath();
      context.moveTo(padding.left, y);
      context.lineTo(width - padding.right, y);
      context.stroke();
    }

    const path = new Path2D();
    path.moveTo(points[0].x, points[0].y);
    for (let i = 1; i < points.length; i += 1) {
      const previous = points[i - 1];
      const current = points[i];
      const midX = (previous.x + current.x) / 2;
      path.bezierCurveTo(midX, previous.y, midX, current.y, current.x, current.y);
    }

    const fillPath = new Path2D(path);
    fillPath.lineTo(points[points.length - 1].x, height - padding.bottom);
    fillPath.lineTo(points[0].x, height - padding.bottom);
    fillPath.closePath();

    context.fillStyle = gradient;
    context.fill(fillPath);
    context.strokeStyle = stroke;
    context.lineWidth = 3;
    context.lineCap = "round";
    context.stroke(path);

    const last = points[points.length - 1];
    context.beginPath();
    context.arc(last.x, last.y, 4, 0, Math.PI * 2);
    context.fillStyle = stroke;
    context.fill();
  }

  function sparklinePath(values, width = 120, height = 38) {
    if (!Array.isArray(values) || values.length < 2) return "";
    const min = Math.min(...values);
    const max = Math.max(...values);
    const spread = Math.max(1, max - min);
    return values.map((value, index) => {
      const x = (index / (values.length - 1)) * width;
      const y = (1 - (value - min) / spread) * height;
      return `${index === 0 ? "M" : "L"}${x.toFixed(1)} ${y.toFixed(1)}`;
    }).join(" ");
  }

  function bindDrawer(drawer) {
    if (!drawer || drawer.dataset.bound === "true") return;
    drawer.dataset.bound = "true";
    drawer.addEventListener("click", (event) => {
      if (event.target.closest("[data-drawer-close]") || event.target.classList.contains("ft-drawer-backdrop")) {
        drawer.dataset.open = "false";
      }
    });
    document.addEventListener("keydown", (event) => {
      if (event.key === "Escape") drawer.dataset.open = "false";
    });
  }

  const logoGradients = [
    "linear-gradient(135deg, #ff7a18 0%, #ff3b30 100%)",
    "linear-gradient(135deg, #4f8cff 0%, #9b87f5 100%)",
    "linear-gradient(135deg, #00d084 0%, #0ea5e9 100%)",
    "linear-gradient(135deg, #f6c453 0%, #ef4444 100%)",
    "linear-gradient(135deg, #14b8a6 0%, #6366f1 100%)",
    "linear-gradient(135deg, #f43f5e 0%, #8b5cf6 100%)"
  ];

  function classifyAsset(symbol, name = "") {
    const raw = `${symbol || ""} ${name || ""}`.toLocaleUpperCase("tr-TR");
    const compact = raw.replace(/[^A-Z0-9ĞÜŞİÖÇ]/g, "");

    if (/(XU100|BIST100|BİST100|BIST30|BİST30)/.test(compact)) return "index";
    if (/(USD|DOLAR)/.test(compact)) return "currency-usd";
    if (/(EUR|EURO)/.test(compact)) return "currency-eur";
    if (/(ALTIN|XAU|GOLD|GRAMALTIN|GAU)/.test(compact)) return "commodity-gold";
    return "stock";
  }

  function logoTextFor(symbol, kind) {
    if (kind === "currency-usd") return "$";
    if (kind === "currency-eur") return "€";
    if (kind === "commodity-gold") return "Au";
    if (kind === "index") return '<span class="material-symbols-outlined">show_chart</span>';
    return initials(symbol, "YT");
  }

  function hashGradient(symbol) {
    const text = String(symbol || "YT");
    const hash = Array.from(text).reduce((sum, char) => sum + char.charCodeAt(0), 0);
    return logoGradients[Math.abs(hash) % logoGradients.length];
  }

  function renderAssetLogo(element, symbol, name) {
    if (!element) return;
    const cleanSymbol = String(symbol || element.dataset.symbol || element.textContent || "YT").trim();
    const kind = classifyAsset(cleanSymbol, name || element.dataset.name);

    element.classList.add("ft-logo");
    element.dataset.assetKind = kind;
    element.dataset.symbol = cleanSymbol;
    element.style.setProperty("--ft-logo-gradient", hashGradient(cleanSymbol));
    element.innerHTML = logoTextFor(cleanSymbol, kind);
  }

  function replaceBrokenLogo(image) {
    const fallback = document.createElement("span");
    fallback.className = image.className || "ft-logo";
    fallback.dataset.assetLogo = "";
    fallback.dataset.symbol = image.dataset.symbol || image.alt || "YT";
    fallback.dataset.name = image.dataset.name || "";
    renderAssetLogo(fallback, fallback.dataset.symbol, fallback.dataset.name);
    image.replaceWith(fallback);
  }

  function enhanceAssetLogos(root = document) {
    root.querySelectorAll("[data-asset-logo]").forEach((element) => {
      const symbol = element.dataset.symbol || element.getAttribute("alt") || element.textContent;
      const name = element.dataset.name || "";

      if (element.tagName === "IMG") {
        element.addEventListener("error", () => replaceBrokenLogo(element), { once: true });
        if (!element.getAttribute("src")) replaceBrokenLogo(element);
        return;
      }

      renderAssetLogo(element, symbol, name);
    });
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", () => enhanceAssetLogos());
  } else {
    enhanceAssetLogos();
  }

  return {
    money,
    percent,
    initials,
    showToast,
    drawAreaChart,
    sparklinePath,
    bindDrawer,
    enhanceAssetLogos
  };
})();
