import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import axios from 'axios';
import Swal from 'sweetalert2';


Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    components: {

    },
    data:{
        selection: '',
        remark: '', 
    },
    methods: {
        onSubmit(e) {
            this.selection = 'A';
            const remarkInput = document.getElementById('Remark_Verify');
            remarkInput.removeAttribute('required');
        
            Swal.fire({
                title: localizedTitle,
                text: localizedText,
                icon: 'question',
                showCancelButton: true,
                confirmButtonText: localizedTSubmit,
                cancelButtonText: localizedTCancel,
                confirmButtonColor: '#28A745',
                cancelButtonColor: '#d33',
                allowOutsideClick: false
            }).then((result) => {
                if (result.isConfirmed) {
                    let input = document.createElement("input");
                    input.setAttribute("type", "hidden");
                    input.setAttribute("name", "Status");
                    input.setAttribute("value", 'A');
                    document.getElementById("myForm").appendChild(input);
                    document.querySelector('#myForm').submit();
                } else {
                    remarkInput.setAttribute('required', '');
                }
            });
        },
        onReject() {
            this.selection = 'X';
            if (this.$refs.form.checkValidity()) {
                Swal.fire({
                    title: localizedTitle,
                    text: localizedText2,
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonText: localizedTSubmit,
                    cancelButtonText: localizedTCancel,
                    confirmButtonColor: '#28A745',
                    cancelButtonColor: '#d33',
                    allowOutsideClick: false
                }).then((result) => {
                    if (result.isConfirmed) {
                        let input = document.createElement("input");
                        input.setAttribute("type", "hidden");
                        input.setAttribute("name", "Status");
                        input.setAttribute("value", 'X');
                        document.getElementById("myForm").appendChild(input);
                        document.querySelector('#myForm').submit();
                    }
                });
            } else {
                Swal.fire({
                    title: localizedTitle2,
                    text: localizedText3,
                    icon: 'warning',
                    confirmButtonText: 'OK',
                    confirmButtonColor: '#3085d6',
                    allowOutsideClick: false
                });
            }
        },
        
    },  
})