import styles from "./theme.module.css"
import { useState } from "react";

import Color from "../../assets/color_theme.svg?react"


function ChangeTheme( {current, themes} ) {

    const [open, setOpen] = useState(false);

    return(
        <div className={styles.container}>

            <button
                className={styles.trigger}
                onClick={() => setOpen(!open)}
            >
                <Color />
            </button>

            {open && (
                <div className={styles.menu}>
                    {themes.map()}
                    
                </div>
            )}
        </div>
    )
}

export default ChangeTheme;