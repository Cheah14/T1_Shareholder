<template>
    <div>
        <div class="table-responsive table-container">
            <table class="table table-bordered" v-if="items && items.length > 0" >
                <tbody v-for="(item, index) in items" :key="index">
                    <td>
                        <div class="image-container">
                            <img alt="image" width="50" height="50" class="img-fluid mb-2" :onerror="`this.onerror=null; this.src='${DEFAULTIMAGEURL}'`" :src="item.imageUrl"/>
                        </div>
                        <div class="text-container">
                            <div class="textL">{{ item.currencyName }}</div>
                            <div class="textS">{{ item.currencyDescr }}</div>
                        </div>
                    </td>
                    <td class="text-right">
                        <div class="textL1">{{ item.walletBalance }}</div>
                        <div class="textS1">≈ {{ item.baseCurrencyBalance }} {{ item.baseCurrencyName }}</div>
                    </td>                               
                </tbody>
            </table>
            <div v-else><br>
                <span><label>{{ nocurrency }}</label></span>
            </div>
        </div>
    </div>
</template>

<script>
export default {

    name: 'Currencytable',
  
    props: {
        items: {
            type: Array,
            default: () => [],
            required: true,
        },   
        nocurrency: {
            type: String,
        }, 
        DEFAULTIMAGEURL: {
            type: String,
            default: "https://pog365.com/files/currency_image/noimage.jpg",
        },
    },
  // data() {
  //   return {
    
  //   };
  // },
  // mounted() {

  // },
  // methods: {
   
  // }
};
</script>

<style>
    .textL {
        font-size: 20px;
        font-weight: bold;
        text-align: left;
    }
    .textS {
        font-size: 14px;
        text-align: left;
    }
    .image-container {
        float: left; /* Float the image container to the left */
        margin-right: 5px; /* Add margin for spacing between image and text */
        /* margin-top: 5px; */
    }
    .text-container {
        overflow: hidden; /* Clear the float and prevent text from wrapping around the image */
    }
    .textL1 {
        font-size: 20px;
        font-weight: bold;
        text-align: right;
    }
    .textS1 {
        font-size: 14px;
        text-align: right;
    }
    .table-container {
        height: auto; 
        overflow-y: auto; 
    }

</style>

