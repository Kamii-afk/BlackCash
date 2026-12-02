import styles from "./mainDashboard.module.css"

import SendIcon from "../../assets/send_icon.svg?react"
import ReceiveIcon from "../../assets/receive_icon.svg?react"
import SaveIcon from "../../assets/save_icon.svg?react"

import Wallet from "../../components/wallet/wallet"
import Transactions from "../../components/transactions/transactions"
import MenuButton from "../../components/menu/menuButton"
import AllTransactions from "../../pages/transactionsPg/allTransactions"

function MainDashboard() {
    var userName = "Shisu";

    function handleMouseMove(e) {
        const rect = e.currentTarget.getBoundingClientRect();

        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        e.currentTarget.style.setProperty("--mouse-x", `${x}px`);
        e.currentTarget.style.setProperty("--mouse-y", `${y}px`);
    }
    
    return (
        <main className={styles.container}>
            <h1 className={styles.user_name} onMouseMove={handleMouseMove}>Hello {userName} </h1>
            <div className={styles.dashboard_grid} onMouseMove={handleMouseMove}>
                <div className={styles.card1}><Wallet/></div>
                <div className={styles.card2}><Transactions/></div>
                <div className={styles.card3}>
                    <MenuButton
                        icon={SendIcon}
                        description={"New Transaction"}
                        ModalComponent={AllTransactions}
                    />
                    <MenuButton
                        icon={ReceiveIcon}
                        description={"New Recipe"}
                    />
                    <MenuButton
                        icon={SaveIcon}
                        description={"Save Money"}
                    />
                    <MenuButton
                        icon={SaveIcon}
                        description={"Save Money"}
                    />
                </div>
            </div>
        </main>
    )
}

export default MainDashboard;