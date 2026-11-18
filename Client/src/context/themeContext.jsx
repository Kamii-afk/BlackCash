import { createContext, useContext, useState, useEffect } from "react";
import  { themes } from "../styles/themes"

const ThemeContext = createContext();

export function ThemeProvider({ children }) {

    const [theme, setTheme] = useState("darkPurple");

    useEffect(() => {
        const selectedTheme = themes[theme];

        Object.entries(selectedTheme).forEach(([key, value]) => {
            document.documentElement.style.setProperty(
                `--${key}-color`,
                value
            );
        });

    }, [theme]);

    function changeTheme(themeName) {
        if (themes[themeName]) {
            setTheme(themeName);
        }
    }

    return (
        <ThemeContext.Provider value={{ theme, changeTheme }}>
            {children}
        </ThemeContext.Provider>
    );
}

export function useTheme() {
    return useContext(ThemeContext);
}