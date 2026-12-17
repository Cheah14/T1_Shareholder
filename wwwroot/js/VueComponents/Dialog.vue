<template>
    <dialog :id="modalid" class="dialog-container">
        <main>
            <div class="header-row">
                <h5 class="dialog-title">{{ title }}</h5>
                <div class="close-button" @click="closeModal"></div>
            </div>
            <slot name="body"></slot>
        </main>
        <footer>
            <slot name="footer">
                <button type="button" class="btn btn-default" @click="closeModal">OK</button>
            </slot>
        </footer>
    </dialog>
</template>

<script>
    export default {
        name: 'VDialog',

        props: {
            title:{
                type: String,
                default: 'My Modal'
            },
            subtitle:{
                type: String,
                default: 'Sub'
            },
            modalid: {
                type: String,
                default: 'myModal'
            }
        },

        data() {
            return {
            
                
            }
        },
        
        mounted() {
        },

        methods: {
            openModal() {

            },
            closeModal() {
                document.querySelector(`#${this.modalid}`).close();
            }
        }
    }
</script>

<style scoped>
    @keyframes fade-in {
        from {
            opacity: 0 !important;
        }
        to {
            opacity: 2  !important;
        }
    }
    
    dialog::backdrop {
        background: rgb(34, 34, 34, .4) !important;
        animation: 0.3s fade-in !important;
    }

    dialog {
        border: 1px solid black !important;
        border-radius: 6px !important;
        width: 100%;
        height: 100%;
        padding: 0 !important;
    }

    dialog > header {
        background: #4f5962 !important;
        color: white !important;
    }

    dialog h3 {
        margin: 0 !important;
    }

    dialog > * {
        padding: 1rem !important;
    }

    .dialog-title {
        font-size: 16px; 
        padding: 5px 10px; 
    }

    .header-row {
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .close-button {
        width: 15px;
        height: 15px;
        position: relative;
        cursor: pointer;
    }

    .close-button::before,
    .close-button::after {
        content: '';
        position: absolute;
        width: 100%;
        height: 2px;
        background-color: #000;
        top: 50%;
        left: 0;
        transform: translateY(-50%);
    }

    .close-button::before {
        transform: rotate(45deg);
    }

    .close-button::after {
        transform: rotate(-45deg);
    }
</style>