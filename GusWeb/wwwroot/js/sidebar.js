// Simple sidebar toggle helpers used by Header and Layout
window.sidebar = {
	toggle: function () {
		document.body.classList.toggle('sidebar-open');
	},
	open: function () {
		document.body.classList.add('sidebar-open');
	},
	close: function () {
		document.body.classList.remove('sidebar-open');
	}
};


