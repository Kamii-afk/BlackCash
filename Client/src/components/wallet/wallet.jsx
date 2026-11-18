import { useEffect, useState } from "react";
import styles from "./wallet.module.css"

function Wallet() {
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

    return(
        <div className={styles.main_card}>
            <div className={styles.content}>
                <h3>Current cash</h3>
                <h1>{model} {parseFloat(cash).toFixed(2)}</h1>
            </div>
            <div className={styles.interaction}>
                <button>test</button>
            </div>
        </div>
    )
}

export default Wallet;