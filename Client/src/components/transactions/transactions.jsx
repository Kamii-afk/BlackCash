import styles from "./transactions.module.css"
import TransactionItem from "./transactionItem";
import { useEffect, useState } from "react";
import { Link, useLocation } from "react-router-dom";
import TransactionSkeleton from "./transactionsSkeletons";

function Transactions() {

    const [loading, setLoading] = useState(true);
    const [transactions, setTransaction] = useState([]);
    const location = useLocation();
    
    useEffect(() => {
        async function getTransactions() {
            try {
                const response = await fetch("http://localhost:5291/api/transactions");

                if(!response.ok) {
                    throw new Error("Failed to fetch Transactions");
                }

                const data = await response.json();

                setTransaction(data);
            }

            catch(error) {
                console.error(error);
            }

            finally {
                setLoading(false);
            }
        }

        getTransactions();
    }, [])
    
    if(loading) {
        return(
            <div className={styles.transactions_card}>
                <h1>Transactions</h1>
                <div className={styles.transactions_list}>
                    {Array.from({ length: 5 }).map((_, index) => (
                        <TransactionSkeleton
                            key={index}
                            delay={index * 0.15}
                        />
                    ))}
                </div>
            </div>
        )
    }
    
    return(
        <div className={styles.transactions_card}>
            <h1>Transactions</h1>
            <div className={styles.transactions_list}>
                {transactions.length === 0 && (
                    <p>Transactions not found</p>
                )}
                {transactions.map((transaction => (
                    <TransactionItem
                    transactionName={transaction.description}
                    value={transaction.amount}
                    date={transaction.date}
                    type={transaction.type}
                    />
                )))}
            </div>
            {location.pathname !== "/transactions" && (
                <div className={styles.button_nav}>
                    <Link to="/transactions" className={styles.button}>See all transactions</Link>
                </div>
            )
            }
        </div>
    )
}

export default Transactions;