<template>
    <div class="row">
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{registerrealname}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table1">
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
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{game}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table2">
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
                                    <td class="text-center" :style="{ color: getPLColor1(modelData.gameProfitAndLoss)}">{{ modelData.gameProfitAndLoss }}</td>
                                    <td class="text-center">{{ modelData.gameBetting }}</td>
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
                                    <td class="text-center">{{ modelData.gameWinning }}</td>
                                    <td class="text-center" :style="{ color: getPLColor2(modelData.gamePLRate)}">{{ modelData.gamePLRate }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{cryptotransfer}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table3">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{cryptodeposit}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{cryptowithdraw}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.cryptoDeposit }}</td>
                                    <td class="text-center">{{ modelData.cryptoWithdraw }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{cryptotransferfee}} ({{modelData.baseCurrency}})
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

        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{othertransfer}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table4">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{bankdeposit}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{bankwithdraw}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.bankDeposit }}</td>
                                    <td class="text-center">{{ modelData.bankWithdraw }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{bankdepositpeople}}
                                    </th>
                                    <th class="text-center">
                                        {{bankwithdrawpeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.bankDepositPeople }}</td>
                                    <td class="text-center">{{ modelData.bankWithdrawPeople }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{firstcharge}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table5">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{firstchargeusdt}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{secondchargeusdt}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.firstCharge }}</td>
                                    <td class="text-center">{{ modelData.secondCharge }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{thirdchargeusdt}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{firstchargepeople}}
                                </th>
                            </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.thirdCharge }}</td>
                                    <td class="text-center">{{ modelData.firstChargePeople }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{secondchargepeople}}
                                    </th>
                                    <th class="text-center">
                                        {{thirdchargepeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.secondChargePeople }}</td>
                                    <td class="text-center">{{ modelData.thirdChargePeople }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{manualtransfer}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table6">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{manualincrease}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{manualdecrease}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.manualIncrease }}</td>
                                    <td class="text-center">{{ modelData.manualDecrease }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{manualincreasepeople}}
                                    </th>
                                    <th class="text-center">
                                        {{manualdecreasepeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.manualIncreasePeople }}</td>
                                    <td class="text-center">{{ modelData.manualDecreasePeople }}</td>
                                </tr>                               
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-12 col-md-4 padding">
            <div class="card card-primary card-outline edit-member-page width h-100">
                <div class="card-header">
                    <div class="card-title">
                        <h3 class="card-title">{{bonusrebate}}</h3>
                    </div>
                </div>
                <div class="card-body">
                    <div class="table-responsive table-container" ref="table7">
                        <table class="table table-bordered">
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{bonus}} ({{modelData.baseCurrency}})
                                    </th>
                                    <th class="text-center">
                                        {{rebate}} ({{modelData.baseCurrency}})
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.activityBonus }}</td>
                                    <td class="text-center"> {{ modelData.rebate }}</td>
                                </tr>                               
                            </tbody>
                            <thead class="table-primary">
                                <tr>
                                    <th class="text-center">
                                        {{bonuspeople}}
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td class="text-center">{{ modelData.activityBonusPeople }}</td>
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

  name: 'ReportTable',
  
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
        othertransfer: {
            type: String,
        },
        bankdeposit: {
            type: String,
        },
        bankwithdraw: {
            type: String,
        },
        bankdepositpeople: {
            type: String,
        },
        bankwithdrawpeople: {
            type: String,
        },
        firstcharge: {
            type: String,
        },
        firstchargeusdt: {
            type: String,
        },
        secondchargeusdt: {
            type: String,
        },
        thirdchargeusdt: {
            type: String,
        },
        firstchargepeople: {
            type: String,
        },
        secondchargepeople: {
            type: String,
        },
        thirdchargepeople: {
            type: String,
        },
        bonusrebate: {
            type: String,
        },
        bonus: {
            type: String,
        },
        rebate: {
            type: String,
        },
        bonuspeople: {
            type: String,
        },
        manualtransfer: {
            type: String,
        },
        manualincrease: {
            type: String,
        },
        manualdecrease: {
            type: String,
        },
        manualincreasepeople: {
            type: String,
        },
        manualdecreasepeople: {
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
        };
    },
    mounted() {
    },
    methods: {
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
    .padding {
        padding-bottom: 10px;
        padding-top: 10px;
    }
</style>


