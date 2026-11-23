import styles from "./transactions.module.css"
import TypeIcon from "../../assets/money.svg?react"

function TransactionItem({transactionName, value, date, type}) {

    const model = "R$";
    const formatedDate = new Date(date).toLocaleDateString("pt-br", {
        day:"2-digit",
        month:"2-digit"
    });

    const typeClass = type === "In"
        ? styles.income
        : styles.expense;
    
    return(
        <div className={styles.item_transaction}>
            <TypeIcon className={`${typeClass} ${styles.transaction_icon}`}></TypeIcon>
            <div className={styles.transaction_info}>
                <h1>{transactionName}</h1>
                <p className={typeClass}>
                    {model} {parseFloat(value).toFixed(2)}
                </p>
            </div>

            <p className={styles.transaction_date}>{formatedDate}</p>
        </div>
    )
}

export default TransactionItem;