<template>
    <div class="row">
        <div class="col-4">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h5 class="card-title">{{registerrealname}}</h5>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="cardContainer1">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{historyregisterpeople}}
                                    </th>
                                    <th class="text-center">
                                        {{historyrealnameregister}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.historyRegisterMember }}</td>
                                    <td class="text-center">{{ modelData.historyRealNameMember }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{registerpeople}}
                                    </th>
                                    <th class="text-center">
                                        {{realnameregisterpeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.registerMember }}</td>
                                    <td class="text-center">{{ modelData.realNameMember }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-4">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h5 class="card-title">{{game}}</h5>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="cardContainer2">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{gameprofitloss}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{gamebetting}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center" :style="{ color: getPLColor1(modelData.gameProfitAndLoss)}">{{ formatCurrency(modelData.gameProfitAndLoss) }}</td>
                                    <td class="text-center">{{ formatCurrency(modelData.gameBetting) }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{gamewinning}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{gameplrate}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ formatCurrency(modelData.gameWinning) }}</td>
                                    <td class="text-center" :style="{ color: getPLColor2(modelData.gamePLRate)}">{{ formatCurrency(modelData.gamePLRate) }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-4">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h5 class="card-title">{{cryptotransfer}}</h5>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="cardContainer3">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{cryptodeposit}}
                                    </th>
                                    <th class="text-center">
                                        {{cryptowithdraw}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody >
                                <tr>
                                    <td class="text-center">{{ modelData.cryptoDeposit }}</td>
                                    <td class="text-center">{{ modelData.cryptoWithdraw }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{cryptotransferfee}}
                                    </th>
                                    <th class="text-center">
                                        {{cryptodepositpeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.cryptoWithdrawFee }}</td>
                                    <td class="text-center">{{ modelData.cryptoDepositPeople }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{cryptowithdrawpeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.cryptoWithdrawPoeple }}</td>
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
export default {

  name: 'ReportTableDash',
  
    props: {
        modelData: {
            type: Object,
            required: true,
        },
        registerrealname: {
            type: String,
        }, 
        historyregisterpeople: {
            type: String,
        },
        historyrealnameregister: {
            type: String,
        },
        registerpeople: {
            type: String,
        },
        realnameregisterpeople: {
            type: String,
        },
        game: {
            type: String,
        },
        gameprofitloss: {
            type: String,
        },
        gamebetting: {
            type: String,
        },
        gamewinning: {
            type: String,
        },
        gameplrate: {
            type: String,
        },
        cryptotransfer: {
            type: String,
        },
        cryptodeposit: {
            type: String,
        },
        cryptowithdraw: {
            type: String,
        },
        cryptotransferfee: {
            type: String,
        },
        cryptodepositpeople: {
            type: String,
        },
        cryptowithdrawpeople: {
            type: String,
        },
        viewall: {
            type: String,
        },
        basecurrency: {
            type: String,
        },
        
    },
    watch: {
        modelData: {
            handler(newVal, oldVal) {
                this.localModelData = newVal;
            },
            deep: true,
            immediate: true, 
        },
    },
    data() {
        return {
            localModelData: {},
            BASE_URL: baseUrl,
        };
    },
 
    methods: {
        formatCurrency(value) {
        if (isNaN(value)) return value;
        const parts = value.toString().split(".");
        const wholePart = parts[0];
        const decimalPart = parts.length > 1 ? parts[1].slice(0, 6) : "000000";
        const formattedWholePart = wholePart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

        return `${formattedWholePart}.${decimalPart}`;
        },
        getPLColor1(gameProfitAndLoss) {
            if (gameProfitAndLoss > 0) {
                return 'black';
            } 
            else if(gameProfitAndLoss < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getPLColor2(gamePLRate) {
            if (gamePLRate > 0) {
                return 'black';
            } 
            else if(gamePLRate < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
    },
};
</script>

<style>
    .table-container {
        height: auto; 
        overflow-y: auto; 
    }
    .table {
        table-layout: fixed;
        width: 100%;
    }
    .card.card-primary.card-outline.edit-member-page.width {
        height: auto; 
        margin-bottom: 0px;
    }
</style>


