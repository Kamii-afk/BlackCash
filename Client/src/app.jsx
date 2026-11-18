import "./components/wallet/wallet"
import Wallet from "./components/wallet/wallet";
import { ThemeProvider } from "./context/themeContext";

function App() {
    return(
        <ThemeProvider>
            <Wallet />
        </ThemeProvider>
    )

}

export default App;