import { useEffect, useState } from "react";
import styles from "./wallet.module.css"
import GoIcon from "../../assets/arrow_next.svg?react"

function Wallet({ children }) {
    var model = "R$";
    
    const [cash, setCash] = useState(0); 
    
    useEffect(() => {
        async function getWallet() {
            try {
                const respose = await fetch("http://localhost:5291/api/wallet");
    
                if(!respose.ok) {
                    throw new Error("Failed to fetch Wallet");
                }
                
                const data = await respose.json();
        
                setCash(data.balance);
            }
    
            catch(error) {
                console.error(error);
            }
            }

            getWallet();
    }, []);

    function handleMouseMove(e) {
        const rect = e.currentTarget.getBoundingClientRect();

        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        e.currentTarget.style.setProperty("--mouse-x", `${x}px`);
        e.currentTarget.style.setProperty("--mouse-y", `${y}px`);
    }

    return(
        <div className={styles.main_card} onMouseMove={handleMouseMove}>
            <div className={styles.content}>
                <h3>Current cash</h3>
                <h1>{model} {parseFloat(cash).toFixed(2)}</h1>
            </div>
            <div className={styles.interaction}>
                <button type="button" aria-label="Add Transaction">
                    <GoIcon className={styles.next_icon} />
                </button>
            </div>
        </div>
    )
}

export default Wallet;