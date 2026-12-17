<template>
    <div>
        <button @click="openPopup(row.MemberId)" class="btn btn-primary"><i class="fa fa-info-circle" aria-hidden="true"></i> {{view}}</button>
        <div v-if="isOpen" class="popup">
            <div class="popup-content">
                <span class="close-button" @click="closePopup">&times;</span><br>
                <h2>{{currency}}</h2>
                <br>
                <div v-if="isLoading">
                </div>
                <div v-else>
                    <currencytable  :items="memberlist.memberbalanceModel" 
                                    :Nocurrency="nocurrency" />
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import Currencytable from './Currencytable';
import axios from 'axios'; 

export default {
    
    name: 'PopUpCurrency',

    components: {
        'currencytable': Currencytable,
    },
  
    props: {
        row: {
            type: Object,
            required: true
        },
        view: {
            type: String,
            required: true
        },
        currency: {
            type: String,
            required: true
        },
        nocurrency: {
            type: String,
            required: true
        },
    },
    data() {
        return {
            isOpen: false,
            isLoading: false, 
            memberlist: {  
                memberbalanceModel: [],
            },
        };
    },

    methods: {
        openPopup(memberId) {
            this.isOpen = true;
            this.isLoading = true; 
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberId,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist = response.data;
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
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
        max-width: 800px;
        width: 600px;
        height: 600px;
        text-align: center;
        border-radius: 5px;
        position: fixed; 
        top: 50%; 
        left: 50%; 
        transform: translate(-50%, -50%); 
        overflow-y: auto;
    }
    .close-button {
        position: absolute;
        top: 0px;
        right: 10px;
        cursor: pointer;
        font-size: 40px; 
        padding: 1px; 
    }
    .popup-button {
        display: block;
        margin: 0 auto;
        text-align: center;
    }
    .table-left{
        text-align: center;
    }


</style>

