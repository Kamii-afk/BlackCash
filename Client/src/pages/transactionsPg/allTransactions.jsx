import styles from "./allTransactions.module.css"
import Transactions from "../../components/transactions/transactions";

function AllTransactions() {
    return(
        <div className={styles.container}>
            <Transactions />
        </div>
    )
}

export default AllTransactions;