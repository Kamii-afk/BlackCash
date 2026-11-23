import { useState } from "react";
import styles from "./transactions.module.css"

function TransactionSkeleton({delay}) {

    return(
        <div className={styles.skeleton_t}>
            <div className={styles.skeleton_i} style={{ animationDelay: `${delay}s` }}></div>
            <div className={styles.skeleton_d} style={{ animationDelay: `${delay}s` }}>
                <h1>PlaceHolder</h1>
                <p>PlaceHolder</p>
            </div>
            <div className={styles.skeleton_d}style={{ animationDelay: `${delay}s` }}>
            <p>PlaceHolder</p>
            </div>
        </div>
    )
}

export default TransactionSkeleton;