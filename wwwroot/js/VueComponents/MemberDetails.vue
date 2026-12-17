<template>
  <div>
    <div class="row">
      <div class="row">
            <div class="col-3">
                <div class="card card-no-border" v-if="items && items.length > 0">
                    <div class="card-body" v-for="(item, index) in items" :key="index">
                        <div v-if="isLoading">
                            <clip-loader :loading="isloading" size="200px"></clip-loader>
                        </div>
                        <div class="form-group" >
                            <div>
                                <span v-if="item.loginUsername"><label>@SharedLocalizer.GetLocalizedHtmlString("Username") : {{item.loginUsername}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Username") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.referralCode"><label>@SharedLocalizer.GetLocalizedHtmlString("Referral_Code") : {{item.referralCode}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Referral_Code") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.registerIp"><label>@SharedLocalizer.GetLocalizedHtmlString("Register_IP") : {{item.registerIp}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Register_IP") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.recentActiveIP"><label>@SharedLocalizer.GetLocalizedHtmlString("Recent_Active_IP") : {{item.recentActiveIP}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Recent_Active_IP") : -</label></span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-3">
                <div class="card card-no-border">
                    <div class="card-body">
                        <div class="form-group">
                            <div>
                                <span v-if="item.fullName"><label>@SharedLocalizer.GetLocalizedHtmlString("Full_Name") : {{item.fullName}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Full_Name") : -</label></span>
                            </div>
                        </div>
                        
                        <div class="form-group">
                            <div>
                                <span v-if="item.mobileNo"><label>@SharedLocalizer.GetLocalizedHtmlString("Mobile_Number") : {{item.mobileNo}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Mobile_Number") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.emailAddr"><label>@SharedLocalizer.GetLocalizedHtmlString("Email_Address") : {{item.emailAddr}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Email_Address") : -</label></span>
                            </div>
                        </div>
                        
                        <div class="form-group">
                            <div>
                                <span v-if="item.memberRank"><label>@SharedLocalizer.GetLocalizedHtmlString("Member_Rank") : {{item.memberRank}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Member_Rank") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.memberGroup"><label>@SharedLocalizer.GetLocalizedHtmlString("Member_Group") : {{item.memberGroup}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Member_Group") : -</label></span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-3">
                <div class="card card-no-border">
                    <div class="card-body">
                        <div class="form-group">
                                <div>
                                <span v-if="item.isEnableLogin === true"><label >@SharedLocalizer.GetLocalizedHtmlString("Allow_Login") : </label> <label :style="{ color: getEnable1(item.isEnableLogin) }"> @SharedLocalizer.GetLocalizedHtmlString("Enable")</label></span>
                                <span v-else-if="item.isEnableLogin === false"><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Login") : </label> <label :style="{ color: getEnable1(item.isEnableLogin) }"> @SharedLocalizer.GetLocalizedHtmlString("Disable")</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Login") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                                <div>
                                <span v-if="item.isEnableGame === true"><label >@SharedLocalizer.GetLocalizedHtmlString("Allow_Play_Game") : </label> <label :style="{ color: getEnable2(item.isEnableGame) }"> @SharedLocalizer.GetLocalizedHtmlString("Enable")</label></span>
                                <span v-else-if="item.isEnableGame === false"><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Play_Game") : </label> <label :style="{ color: getEnable2(item.isEnableGame) }"> @SharedLocalizer.GetLocalizedHtmlString("Disable")</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Play_Game") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.isEnableReferral === true "><label >@SharedLocalizer.GetLocalizedHtmlString("Allow_Referral") : </label> <label :style="{ color: getEnable3(item.isEnableReferral) }"> @SharedLocalizer.GetLocalizedHtmlString("Enable")</label></span>
                                <span v-else-if="item.isEnableReferral === false"><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Referral") : </label> <label :style="{ color: getEnable3(item.isEnableReferral) }"> @SharedLocalizer.GetLocalizedHtmlString("Disable")</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Allow_Referral") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.status === 'A'"><label >@SharedLocalizer.GetLocalizedHtmlString("Status") : </label> <label :style="{ color: getStatusColor2(item.status) }"> @SharedLocalizer.GetLocalizedHtmlString("Active")</label></span>
                                <span v-else-if="item.status === 'X'"><label>@SharedLocalizer.GetLocalizedHtmlString("Status") : </label> <label :style="{ color: getStatusColor2(item.status) }"> @SharedLocalizer.GetLocalizedHtmlString("Inactive")</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Status") : -</label></span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-3">
                <div class="card card-no-border">
                    <div class="card-body">
                        <div class="form-group">
                                <div>
                                <span v-if="item.dateRegister === '0001-01-01T00:00:00'"><label>@SharedLocalizer.GetLocalizedHtmlString("Register_Date") : -</label></span>
                                <span v-else-if="item.dateRegister"><label>@SharedLocalizer.GetLocalizedHtmlString("Register_Date") : {{item.dateRegister.replace('T', ' ')}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Register_Date") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.dateLastLogin === '0001-01-01T00:00:00'"><label>@SharedLocalizer.GetLocalizedHtmlString("Last_Login_Date") : -</label></span>
                                <span v-else-if="item.dateLastLogin"><label>@SharedLocalizer.GetLocalizedHtmlString("Last_Login_Date") : {{item.dateLastLogin.replace('T', ' ')}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Last_Login_Date") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.directUpline"><label>@SharedLocalizer.GetLocalizedHtmlString("Upline_Name") : {{item.directUpline}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Upline_Name") : -</label></span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div>
                                <span v-if="item.adminRemark"><label>@SharedLocalizer.GetLocalizedHtmlString("Remark") : {{item.adminRemark}}</label></span>
                                <span v-else><label>@SharedLocalizer.GetLocalizedHtmlString("Remark") : -</label></span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-12">
                <div class="table-responsive">
                    <table class="table table-bordered" v-if="item.memberwalletModel && item.memberwalletModel.length > 0">
                        <thead>
                            <tr>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Member_ID")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Account_Number")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Account_Name")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Last_Transaction_Date")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Last_Transaction_Amount")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Bank_Name")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Bank_Description")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Wallet_Mode")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Wallet_Mode_Name")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Wallet_Mode_Description")
                                </th>
                                <th>
                                    @SharedLocalizer.GetLocalizedHtmlString("Status")
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="(m, index) in item.memberwalletModel" :key="index">
                                <td>{{ m.memberId }}</td>
                                <td>{{ m.accNo }}</td>
                                <td>{{ m.accName }}</td>
                                <td>
                                <span v-if="m.lastTransDate === '0001-01-01T00:00:00'">-</span>
                                <span v-else-if="m.lastTransDate">{{m.lastTransDate.replace('T', ' ')}}</span>
                                <span v-else>-</span>
                                </td>
                                <td>
                                <span v-if="m.lastTransAmt === ''">-</span>
                                <span v-else-if="m.lastTransAmt">{{m.lastTransAmt}}</span>
                                <span v-else>-</span>
                                </td>
                                <td>{{ m.bankName }}</td>
                                <td>{{ m.bankDescr }}</td>
                                <td>{{ m.walletMode }}</td>
                                <td>{{ m.walletModeName }}</td>
                                <td>{{ m.walletModeDescr }}</td>
                                <td>
                                <span :style="{ color: getStatusColor1(m.status) }" v-if="m.status === 'A'">@SharedLocalizer.GetLocalizedHtmlString("Active")</span>
                                <span :style="{ color: getStatusColor1(m.status) }" v-else>@SharedLocalizer.GetLocalizedHtmlString("Inactive")</span>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div v-else><span><label>@SharedLocalizer.GetLocalizedHtmlString("No_Record")</label></span></div>
                </div>
            </div>
        </div>
    </div>
      <div class="row">
        <div class="col-6">
          <h6>{{currency}}</h6>
          <currencytable :items="item.memberbalanceModel" />
        </div>
      </div>
  </div>
</template>

<script>
import Currencytable from './Currencytable'; 
import ClipLoader from './Loading';

export default {
    components: {
        'currencytable': Currencytable,
        'clip-loader': ClipLoader,
    },
    created() {
    },
    props: {
        memberid:{
            type: String,
            require: true,
        },
        items: {
            type: Object,
            default: () => [],
            required: true,
        },
        isloading: {
            type: Boolean,
        },
        currency: {
            type: String,
            required: true
        },
    },
    methods:{
        getStatusColor(statusDescr) {
            if (statusDescr === 'Active') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusColor1(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusColor2(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getEnable1(isEnableLogin) {
            if (isEnableLogin === true) {
                return 'green';
            } else {
                return 'red';
            }
        },   
        getEnable2(isEnableGame) {
            if (isEnableGame === true) {
                return 'green';
            } else {
                return 'red';
            }
        },    
        getEnable3(isEnableReferral) {
            if (isEnableReferral === true) {
                return 'green';
            } else {
                return 'red';
            }
        },        
    }
};

</script>
