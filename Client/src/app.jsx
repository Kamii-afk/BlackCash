import { BrowserRouter, Routes, Route } from "react-router-dom";
import { ThemeProvider } from "./context/themeContext";

import Dashboard from "./pages/mainDashboard"

function App() {
    return(
        <ThemeProvider>
            <BrowserRouter>
                <Routes>
                    <Route path="/" element={<Dashboard />} />
                </Routes>
            </BrowserRouter>
        </ThemeProvider>
    )

}

export default App;