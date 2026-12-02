window.skillBridgeTheme = {
  get: () => {
    const saved = localStorage.getItem("skillbridge-theme");
    const dark = saved ? saved === "dark" : window.matchMedia("(prefers-color-scheme: dark)").matches;
    document.documentElement.dataset.theme = dark ? "dark" : "light";
    return dark;
  },
  set: (dark) => {
    const theme = dark ? "dark" : "light";
    document.documentElement.dataset.theme = theme;
    localStorage.setItem("skillbridge-theme", theme);
  }
};
