import styles from "./mainDashboard.module.css"

import SendIcon from "../assets/send_icon.svg?react"
import ReceiveIcon from "../assets/receive_icon.svg?react"
import SaveIcon from "../assets/save_icon.svg?react"

import Wallet from "../components/wallet/wallet"
import Transactions from "../components/transactions/transactions"
import MenuButton from "../components/menu/menuButton"

function MainDashboard() {
    var userName = "Shisu";
    
    return (
        <main className={styles.container}>
            <h1 className={styles.user_name}>Hello {userName} </h1>
            <div className={styles.dashboard_grid}>
                <div className={styles.card1}><Wallet/></div>
                <div className={styles.card2}><Transactions/></div>
                <div className={styles.card3}>
                    <MenuButton
                        icon={SendIcon}
                        description={"New Transaction"}
                    />
                    <MenuButton
                        icon={ReceiveIcon}
                        description={"New Recipe"}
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