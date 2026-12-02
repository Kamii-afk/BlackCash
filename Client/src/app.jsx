import { BrowserRouter, Routes, Route } from "react-router-dom";
import { ThemeProvider } from "./context/themeContext";

import Dashboard from "./pages/mainDashboard/mainDashboard"
import AllTransactions from "./pages/transactionsPg/allTransactions"

function App() {
    return(
        <ThemeProvider>
            <BrowserRouter>
                <Routes>
                    <Route path="/" element={<Dashboard />} />
                    <Route path="/transactions" element={<AllTransactions />}></Route>
                </Routes>
            </BrowserRouter>
        </ThemeProvider>
    )

}

export default App;