import { useState } from "react";
import styles from "./menuButton.module.css"
import Modal from "../modal/modal";

function MenuButton({icon: Icon, description, ModalComponent, modalProps = {} }) {

    const [modal, setModal] = useState(false);
    
    return(
        <div className={styles.container}>
            <div className={styles.circle_card} onClick={() => setModal(true)}>
                <Icon className={styles.icon}></Icon>
            </div>
            <div className={styles.description}>
                <p>{description}</p>
            </div>

            {modal && (
                <Modal onClose={() => setModal(false)}>
                    <ModalComponent {...modalProps} />
                </Modal>
            )}
        </div>
    )
}

export default MenuButton;