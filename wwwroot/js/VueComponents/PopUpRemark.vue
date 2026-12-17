<template>
    <div>
        <button @click="openPopup" class="btn btn-primary"><i class="fa fa-info-circle" aria-hidden="true"></i> View</button>
        <div v-if="isOpen" class="popup">
            <div class="popup-content">
                <span class="close-button" @click="closePopup">&times;</span><br>
                <h2>Remark Info</h2>
                <div>{{ row.Remark }}</div>
            </div>
        </div>
    </div>
</template>

<script>
export default {

    props: {
        row: {
            type: Object,
            required: true
        }
    },
    data() {
        return {
            isOpen: false,
        }; 
    },
    methods: {
        openPopup() {
            this.isOpen = true;
        },
        closePopup() {
            this.isOpen = false;
        }
    }
};
</script>

<style>
    .popup {
        display: flex;
        position: fixed;
        z-index: 9999;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(0, 0, 0, 0.5);
        overflow: hidden;
    }
    .popup-content {
        background-color: #fefefe;
        margin: auto;
        padding: 20px;
        max-width: 600px;
        text-align: center;
        border-radius: 5px;
        position: fixed; 
        top: 50%; 
        left: 50%; 
        transform: translate(-50%, -50%); 
    }
    .close-button {
        position: absolute;
        top: 0px;
        right: 10px;
        cursor: pointer;
        font-size: 40px; 
        padding: 1px; 
    }
    .qr-code img {
        width: 200px;
        height: 200px;
        margin-bottom: 10px;
    }
    .popup-button {
        display: block;
        margin: 0 auto;
        text-align: center;
    }
</style>

