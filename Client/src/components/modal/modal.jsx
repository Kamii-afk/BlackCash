import { createPortal } from "react-dom"
import styles from "./modal.module.css"

function Modal( {children, onClose} ) {
    return createPortal(
        <div className={styles.overlay} onClick={onClose} onMouseMove={(e) => e.stopPropagation()}>
            <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
                {children}
            </div>
        </div>,
        document.body
    );
}

export default Modal;