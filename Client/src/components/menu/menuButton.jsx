import styles from "./menuButton.module.css"

function MenuButton({icon: Icon, description}) {

    return(
        <div className={styles.container}>
            <div className={styles.circle_card}>
                <Icon className={styles.icon}></Icon>
            </div>
            <div className={styles.description}>
                <p>{description}</p>
            </div>
        </div>
    )
}

export default MenuButton;