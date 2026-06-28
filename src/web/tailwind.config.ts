import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        surface: "#F7FAF8",
        panel: "#FFFFFF",
        ink: "#24313A",
        primary: "#2F7D7E",
        secondary: "#7868A6",
        success: "#3F8F68",
        warning: "#C6923A",
        danger: "#B85B5B"
      },
      borderRadius: {
        ui: "6px"
      }
    }
  },
  plugins: []
};

export default config;

