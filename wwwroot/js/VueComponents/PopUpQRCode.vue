<template>
    <div>
        <button @click="openPopup(row.BankAccNo)" class="btn btn-primary"><i class="fa fa-qrcode" aria-hidden="true"></i> {{qrcode}}</button>
        <div v-show="isOpen" class="popup">
            <div class="popup-content">
                <span class="close-button" @click="closePopup">&times;</span><br>
                <h2>{{withdrawalaccount}}</h2>
                <div :id="'qrcode_' + row.BankAccNo" class="qrcodedepo"></div>
                <div class="row">
                    <div class="col-12">
                        <table>
                            <tbody>
                                <tr>
                                    <td class="col-8">
                                        <div class="table-left">{{withdrawaccountaddress}}:</div>
                                        <div class="table-left">{{ row.BankAccNo }}</div>
                                    </td>
                                    <td class="col-2">
                                        <button class="copy-button btn btn-primary" v-on:click="copyRowData2(row)"><i class="fa fa-clipboard" aria-hidden="true"></i> {{copy}}</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="col-8">
                                        <div class="table-left">{{withdrawalamount}}:</div>
                                        <div class="table-left">{{ row.Amount }}</div>
                                    </td>
                                    <td class="col-2">
                                        <button class="copy-button btn btn-primary" v-on:click="copyRowData(row)"><i class="fa fa-clipboard" aria-hidden="true"></i> {{copy}}</button>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>
<script>
import qrcode from 'qrcode-generator'
export default {

    props: {
        row: {
            type: Object,
            required: true
        },
        withdrawalaccount: {
            type: String,
            required: true
        },
        withdrawalamount: {
            type: String,
            required: true
        },
        qrcode: {
            type: String,
            required: true
        },
        withdrawaccountaddress: {
            type: String,
            required: true
        },
        copy: {
            type: String,
            required: true
        },
        successcopymessage: {
            type: String,
            required: true
        },
    },
    data() {
        return {
            isOpen: false,
            qrData: '',
        };
    },
    methods: {
        openPopup(acc_no) {
            this.isOpen = true;
            this.generateQRCode(acc_no); 
        },
        closePopup() {
            this.isOpen = false;
        },
        copyRowData(row) {
            const textToCopy = row.Amount;
            const textarea = document.createElement('textarea');
            textarea.value = textToCopy;
            document.body.appendChild(textarea);
            textarea.select();
            document.execCommand('copy');
            document.body.removeChild(textarea);
            var localizedMessage2 = document.getElementById("SuccessCopyMessageAmount").textContent;
            Toastr('success',localizedMessage2);
        },
        copyRowData2(row) {
            const textToCopy = row.BankAccNo;
            const textarea = document.createElement('textarea');
            textarea.value = textToCopy;
            document.body.appendChild(textarea);
            textarea.select();
            document.execCommand('copy');
            document.body.removeChild(textarea);
            var localizedMessage = document.getElementById("SuccessCopyMessage").textContent;
            Toastr('success',localizedMessage);
        },
        generateQRCode (bankAccNo) {
            this.qrData = bankAccNo;
            var typeNumber = 0;
            var errorCorrectionLevel = 'L';
            var qr = qrcode(typeNumber, errorCorrectionLevel);
            qr.addData(this.qrData);
            qr.make();
            const uniqueId = `qrcode-${bankAccNo}`;
      
            document.getElementById(`qrcode_${bankAccNo}`).innerHTML = qr.createImgTag(7, 19);
            this.QRdataURL = qr.createDataURL(7, 19);
        },
    },
  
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
        overflow: auto;
    }
    .popup-content {
        background-color: #fefefe;
        margin: 20% auto;
        padding: 20px;
        max-width: 1000px;
        width: 1000px;
        height: 500px;
        text-align: center;
        border-radius: 5px;
        position: relative; 
    }
    .close-button {
        position: absolute;
        top: 0px;
        right: 20px;
        cursor: pointer;
        font-size: 40px; 
        padding: 1px; 
        bottom: 20px;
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
    .table-left{
        text-align: center;
    }
    .noBorder {
        border:none !important;
        background-color: white;
    }
    .nobackgroundcolor{
        background-color: white;
    }
    .remove-table-hover tr:hover{
        background-color: unset !important;
    }
</style>

