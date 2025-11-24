(function () {
	"use strict";

	function isTypingInInput(e) {
		const target = e.target;
		if (!target) return false;
		const tag = (target.tagName || "").toLowerCase();
		if (tag === "input" || tag === "textarea" || tag === "select") return true;
		// contenteditable
		if (target.isContentEditable) return true;
		return false;
	}

	function navigateTo(path) {
		// Prefer Blazor SPA navigation if available
		if (window.Blazor && typeof window.Blazor.navigateTo === "function") {
			window.Blazor.navigateTo(path);
		} else {
			window.location.href = path;
		}
	}

	function focusSearch() {
		const el = document.querySelector(".search-bar input");
		if (el) {
			el.focus();
			el.select?.();
		}
	}

	function toggleTheme() {
		// Trigger existing Blazor handler to keep state in sync
		const btn = document.querySelector(".theme-toggle");
		btn && btn.click();
	}

	function toggleSidebar() {
		if (window.sidebar && typeof window.sidebar.toggle === "function") {
			window.sidebar.toggle();
		}
	}

	function isOnProductDetail() {
		return typeof window.location.pathname === "string" && /^\/product\/\d+/.test(window.location.pathname);
	}

	function productToggleFavorite() {
		// Try to click the favorite button on the product detail page
		const btn = document.querySelector(".product-actions .btn.btn-outline-secondary");
		btn && btn.click();
	}

	function productToggleCart() {
		// If "Удалить" (already in cart) button exists, click it; otherwise click "В корзину"
		const removeBtn = document.querySelector(".product-cart-controls .btn.btn-danger");
		if (removeBtn) { removeBtn.click(); return; }
		const addBtn = document.querySelector(".product-actions .btn.btn-primary");
		addBtn && addBtn.click();
	}

	function buildHelpModal() {
		if (document.getElementById("hotkeys-help-overlay")) return;

		const overlay = document.createElement("div");
		overlay.className = "modal-backdrop";
		overlay.id = "hotkeys-help-overlay";
		overlay.addEventListener("click", closeHelp);

		const modal = document.createElement("div");
		modal.className = "modal small";
		modal.style.maxHeight = "none";
		modal.style.padding = "18px 18px";
		modal.addEventListener("click", function (e) { e.stopPropagation(); });

		const title = document.createElement("h3");
		title.textContent = "Горячие клавиши";

		const list = document.createElement("div");
		list.className = "hotkeys-list";
		list.style.display = "grid";
		list.style.rowGap = "8px";
		list.style.fontSize = "0.95rem";
		list.innerHTML = [
			"<div style='font-weight:600;margin-bottom:4px;'>Страница товара</div>",
			"<div><b>Ctrl + Alt + L</b> — Добавить/убрать из избранного</div>",
			"<div><b>Ctrl + Alt + A</b> — Добавить/убрать из корзины</div>",
			"<div style='font-weight:600;margin:10px 0 4px;'>Глобальные</div>",
			"<div><b>Ctrl + Alt + H</b> — Главная</div>",
			"<div><b>Ctrl + Alt + G</b> — Каталог</div>",
			"<div><b>Ctrl + Alt + K</b> — Фокус на поиск</div>",
			"<div><b>Ctrl + Alt + M</b> — Открыть/закрыть меню</div>",
			"<div><b>Ctrl + Alt + T</b> — Переключить тему</div>",
			"<div><b>Ctrl + Alt + C</b> — Корзина</div>",
			"<div><b>Ctrl + Alt + F</b> — Избранное</div>",
			"<div><b>Ctrl + Alt + P</b> — Профиль / Войти</div>",
			"<div style='margin-top:8px;color:#6c757d'>Esc — закрыть это окно</div>"
		].join("");

		const footer = document.createElement("div");
		footer.className = "btn-group";
		const closeBtn = document.createElement("button");
		closeBtn.className = "btn cancel";
		closeBtn.textContent = "Закрыть";
		closeBtn.addEventListener("click", closeHelp);
		footer.appendChild(closeBtn);

		modal.appendChild(title);
		modal.appendChild(list);
		modal.appendChild(footer);
		overlay.appendChild(modal);
		document.body.appendChild(overlay);

		function onEsc(e) {
			if (e.key === "Escape") {
				closeHelp();
			}
		}
		overlay.__escHandler = onEsc;
		document.addEventListener("keydown", onEsc);
	}

	function closeHelp() {
		const overlay = document.getElementById("hotkeys-help-overlay");
		if (overlay) {
			document.removeEventListener("keydown", overlay.__escHandler || (() => {}));
			overlay.remove();
		}
	}

	function onKeyDown(e) {
		// Use Ctrl + Alt + Key; ignore when typing in inputs (except K to focus search)
		const ctrlAlt = e.ctrlKey && e.altKey && !e.shiftKey && !e.metaKey;
		if (!ctrlAlt) return;

		// Use e.code for layout-independent behavior (works for RU/EN)
		const code = e.code || "";
		switch (code) {
			case "KeyH":
				e.preventDefault(); navigateTo("/"); break;
			case "KeyG":
				e.preventDefault(); navigateTo("/catalog"); break;
			case "KeyK":
				e.preventDefault(); focusSearch(); break;
			case "KeyM":
				e.preventDefault(); toggleSidebar(); break;
			case "KeyT":
				e.preventDefault(); toggleTheme(); break;
			case "KeyC":
				e.preventDefault(); navigateTo("/cart"); break;
			case "KeyF":
				e.preventDefault(); navigateTo("/favorites"); break;
			case "KeyP":
				e.preventDefault(); navigateTo("/profile"); break;
			// Product detail specific
			case "KeyL":
				if (isOnProductDetail()) { e.preventDefault(); productToggleFavorite(); }
				break;
			case "KeyA":
				if (isOnProductDetail()) { e.preventDefault(); productToggleCart(); }
				break;
			default:
				break;
		}
	}

	window.hotkeys = {
		init: function () {
			if (this._inited) return;
			window.addEventListener("keydown", onKeyDown, { passive: false });
			this._inited = true;
		},
		showHelp: function () {
			buildHelpModal();
		},
		dispose: function () {
			window.removeEventListener("keydown", onKeyDown);
			this._inited = false;
		}
	};
})();


