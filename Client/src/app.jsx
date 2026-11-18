import Transactions from "./components/transactions/transactions";
import "./components/wallet/wallet"
import Wallet from "./components/wallet/wallet";
import { ThemeProvider } from "./context/themeContext";

function App() {
    return(
        <ThemeProvider>
            <Wallet></Wallet>
            <Transactions></Transactions>
        </ThemeProvider>
    )

}

export default App;