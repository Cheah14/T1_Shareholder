import Vue from 'vue';
import $ from 'jquery';
import 'bootstrap';
import '../../adminlte.js'
import '../../lib/jquery-easing/jquery.easing';
import Toastr from '../helpers/Toastr.js';

window.jQuery = $;
window.$ = $;
window.Vue = Vue;
window.Toastr = Toastr;

Vue.component('dialog-modal', require('../VueComponents/Dialog.vue').default);
Vue.component('bread-crumb', require('../VueComponents/BreadCrumb.vue').default);
Vue.component('dialog2-modal', require('../VueComponents/Dialog2.vue').default);
//Vue.component('pop-up-currency', require('../VueComponents/PopUpCurrency.vue').default);


// Make window.i18n reactive for Vue 2
window.i18n = window.i18n || {};
const i18n = Vue.observable({ ...window.i18n });

// Make it globally accessible in all Vue components
Vue.prototype.$t = i18n;

// Optional: if window.i18n updates after Vue mounts, merge changes
document.addEventListener("DOMContentLoaded", () => {
    Object.assign(i18n, window.i18n);
});




document.addEventListener("DOMContentLoaded", function(event) {
    
        //if (controllerName || actionName)
        //{
        // let actionControllerName = `${actionName}-${controllerName}`;
        // // console.log(actionControllerName);
        // let listClass = document.querySelector(`#${actionControllerName}`);
        // if (listClass) {
        //     listClass.classList.add('active');
        // }
        // // console.log(listClass.parentNode.parentNode.parentNode);
        // let parentListClass = listClass.parentNode.parentNode.parentNode ?? ""; // listClass.parentElement.parentElement.parentElement;
        // //console.log({parentListClass});
        // if (parentListClass) {
        //     parentListClass.classList.add('menu-is-opening', 'menu-open');
        //     let parentFirstChildClass = listClass.parentNode.parentNode.parentNode.firstElementChild ?? "";
        //     if (parentFirstChildClass)
        //     {
        //         parentFirstChildClass.classList.add('active');
        //     }
        // }
    if (controllerName || actionName) {
        let actionControllerName = `${actionName}-${controllerName}`;
        let listClass = document.querySelector(`#${actionControllerName}`);
        if (listClass) {
            listClass.classList.add('active');
            let parentListClass = listClass.parentNode;
            if (parentListClass) {
                parentListClass = parentListClass.parentNode;
            if (parentListClass) {
                    parentListClass = parentListClass.parentNode;
                        if (parentListClass) {
                            parentListClass.classList.add('menu-is-opening', 'menu-open');
                            let parentFirstChildClass = parentListClass.firstElementChild;
                        if (parentFirstChildClass) {
                            parentFirstChildClass.classList.add('active');
                        }
                    }
                }
            }
        }
    }
});