<template>
    <div class="spinner-container" v-show="loading">
        <div class="spinner">
            <div class="bounce1"></div>
            <div class="bounce2"></div>
            <div class="bounce3"></div>
        </div>
    </div>
</template>

<script>
export default {
  
    name: 'ClipLoader',

    props: {
        loading: {
            type: Boolean,
            default: true
        },
        color: { 
            type: String,
            default: '#5dc596'
        },
        size: {
            type: String,
            default: '35px'
        },
        radius: {
            type: String,
            default: '100%'
        }
    }
}
</script>

<style>

    .spinner-container {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(255, 255, 255, 0.8); 
        z-index: 9999;
        display: flex;
        justify-content: center;
        align-items: center;
    }
    .spinner {
        display: flex;
        justify-content: center;
        align-items: center;
    }
    .spinner > div {
        width: 32px;
        height: 32px;
        background-color: #68cfad;
        border-radius: 100%;
        display: inline-block;
        margin: 0 4px;
        -webkit-animation: sk-bouncedelay 1.4s infinite ease-in-out both;
        animation: sk-bouncedelay 1.4s infinite ease-in-out both;
    }
    .spinner .bounce1 {
        -webkit-animation-delay: -0.32s;
        animation-delay: -0.32s;
    }
    .spinner .bounce2 {
        -webkit-animation-delay: -0.16s;
        animation-delay: -0.16s;
    }
    @-webkit-keyframes sk-bouncedelay {
        0%, 80%, 100% { -webkit-transform: scale(0) }
        40% { -webkit-transform: scale(1.0) }
    }
    @keyframes sk-bouncedelay {
        0%, 80%, 100% { 
            -webkit-transform: scale(0);
            transform: scale(0);
        } 40% { 
            -webkit-transform: scale(1.0);
            transform: scale(1.0);
        }
    }

</style>

