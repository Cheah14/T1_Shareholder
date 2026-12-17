<template>
  <dialog :id="modalid" class="dialog-container">
    <main>
      <div class="header-row">
        <h5 class="dialog-title">{{ title }}</h5>
        <button class="close-top" @click="closeModal2">×</button>
      </div>

      <!-- Tabs -->
      <div class="tab-container">
        <button
          v-for="(tab, index) in tabs"
          :key="index"
          :class="['tab-button', { active: activeTab === index }]"
          @click="activeTab = index"
        >
          {{ tab }}
        </button>
      </div>

      <!-- ===================== MEMBER INFO TAB ===================== -->
      <div v-if="activeTab === 0" class="tab-content">
        <div class="member-info-grid">
          <!-- Left Column -->
          <div class="left-col">

            <!-- BASIC INFO -->
            <div class="info-card">
              <div class="card-header">{{ t.basicinfo }}</div>
              <div class="card-body">
                <div class="info-row"><div class="label">{{ t.memberid }}</div><div class="value">{{ memberlist.memberId || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.uplinename }}</div><div class="value">{{ memberlist.directUpline || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.risktag }}</div><div class="value">{{ memberlist.riskTag || '-' }}</div></div>
                <hr />
                <div class="info-row"><div class="label">{{ t.registerdate }}</div><div class="value">{{ memberlist.dateRegister && !memberlist.dateRegister.startsWith('1900-01-01') ? memberlist.dateRegister.split('.')[0].replace('T', ' '): '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.registerip }}</div><div class="value">{{ memberlist.registerIP || '-' }}</div></div>
                <div class="info-row"><div class="label">Register Location</div><div class="value">{{ memberlist.registerLocation || '-' }}</div></div>
                <div class="info-row"><div class="label">Register Device</div><div class="value">{{ memberlist.registerFingerprint2 || '-' }}</div></div>
                <hr />
                <div class="info-row"><div class="label">{{ t.recentactiveip }}</div><div class="value">{{ memberlist.recentActiveIP || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.lastlogindate }}</div><div class="value">{{ memberlist.dateLastLogin && !memberlist.dateLastLogin.startsWith('1900-01-01') ? memberlist.dateLastLogin.split('.')[0].replace('T', ' '): '-' }}</div></div>
                <div class="info-row"><div class="label">Login Fail Counter</div><div class="value">{{ memberlist.lastLoginFailCount || '-' }}</div></div>
              </div>
            </div>

            <!-- ACCOUNT INFO -->
            <div class="info-card">
              <div class="card-header">{{ t.accountinfo }}</div>
              <div class="card-body">
                <div class="info-row"><div class="label">{{ t.fullname }}</div><div class="value">{{ memberlist.fullName || '-' }}</div></div>
                
                <div class="info-row"><div class="label">{{ t.mobilenumber }}</div><div class="value">{{ memberlist.mobileNo || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.emailaddress }}</div><div class="value">{{ memberlist.emailAddr || '-' }}</div></div>
                
                <div class="info-row"><div class="label">Group</div><div class="value">{{ memberlist.memberGroupName || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.memberrank}}</div><div class="value">{{ memberlist.memberRankName || '-' }}</div></div>
                <div class="info-row"><div class="label">{{ t.referralrank}}</div><div class="value">{{ memberlist.referralRankName || '-' }}</div></div>
              </div>
            </div>
          </div>

          <!-- Right Column -->
          <div class="right-col">
            <!-- FUND INFO -->
            <div class="info-card">
              <div class="card-header">{{ t.fundinfo }}</div>
              <div class="card-body">
                <div class="info-row"><div class="label">{{ t.depositcount}}</div><div class="value">{{ memberlist.depositCount || 0 }}</div></div>
                <div class="info-row"><div class="label">{{ t.depositamount  }}</div><div class="value">{{ memberlist.depositAmount || '0.00' }}</div></div>
                <div class="info-row"><div class="label">{{ t.withdrawcount }}</div><div class="value">{{ memberlist.withdrawCount || 0 }}</div></div>
                <div class="info-row"><div class="label">{{ t.withdrawamount }}</div><div class="value">{{ memberlist.withdrawAmount || '0.00' }}</div></div>
                <hr />
                <div class="info-row"><div class="label">Cash Balance</div><div class="value">{{ memberlist.cashBalance || '0.00' }}</div></div>
                <div class="info-row"><div class="label">Promo Balance</div><div class="value">{{ memberlist.vaultBalance || '0.00' }}</div></div>
                <div class="info-row"><div class="label">Point Balance</div><div class="value">{{ memberlist.pointBalance || '0.00' }}</div></div>
              </div>
            </div>

            <!-- OPERATION INFO -->
            <div class="info-card">
              <div class="card-header">{{ t.operationinfo }}</div>
              <div class="card-body">
                <div class="info-row"><div class="label">{{ t.allowlogin }}</div><div class="value" :class="memberlist.isEnableLogin ? 'on' : 'off'">{{ memberlist.isEnableLogin ? t.enable : t.disable }}</div></div>
                <div class="info-row"><div class="label">{{ t.allowplaygame }}</div><div class="value" :class="memberlist.isEnableGame ? 'on' : 'off'">{{ memberlist.isEnableGame ? t.enable : t.disable }}</div></div>
                <div class="info-row"><div class="label">{{ t.allowreferral }}</div><div class="value" :class="memberlist.isEnableReferral ? 'on' : 'off'">{{ memberlist.isEnableReferral ? t.enable : t.disable }}</div></div>
                <div class="info-row"><div class="label">{{ t.status }}</div><div class="value" :class="memberlist.status === 'A' ? 'on' : 'off'">{{ memberlist.status === 'A' ? t.active : t.inactive }}</div></div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div v-else-if="activeTab === 1" class="tab-content">
        <div class="row mb-2">
          <div class="col-md-3">
            <div class="date-range-row">
              <input type="date"
                class="form-control date-field from"
                v-model="withdrawAccountFromDate"
                @click="openDatePicker($event)"
                @focus="openDatePicker($event)">
                
              <input type="date"
                class="form-control date-field to"
                v-model="withdrawAccountToDate"
                @click="openDatePicker($event)"
                @focus="openDatePicker($event)">
            </div>
          </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadWithdrawAccount">{{ t.search }}</button>
        </div>
      </div>
      <div v-if="localWithdrawAccount.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
              <th>{{ t.bank }}</th>
              <th>{{ t.account_no }}</th>
              <th>{{ t.accountname }}</th>
              <th>{{ t.descr }}</th>
              <th>{{ t.last_transaction_date }}</th>
              <th>{{ t.last_transaction_amount }}</th>
              <th>{{ t.exttranscode }}</th>
              <th>{{ t.status }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localWithdrawAccount" :key="i">
              <td>{{ row.wBankName }}</td>
              <td>{{ row.accNo }}</td>
              <td>{{ row.accName }}</td>
              <td>{{ row.descr }}</td>
              <td>{{ row.lastTransDate && !row.lastTransDate.startsWith('1900-01-01') ? row.lastTransDate.split('.')[0].replace('T', ' '): '-' }}</td>
              <td>{{ row.lastTransAmt.toFixed(2) }}</td>
              <td>{{ row.extTransCode }}</td>
              <td>{{ row.statusDescr }}</td>
            </tr>
          </tbody>
        </table>
      </div>


      <p v-else class="no-data">{{ t.norecordfound }}</p>
    </div>

      <!-- ===================== ACCOUNT CHANGE TAB ===================== -->
      <div v-else-if="activeTab === 2" class="tab-content">
      <!-- Filters -->
      <div class="row mb-2">
        <div class="col-md-3">
            <div class="date-range-row">
                <input type="date"
                  class="form-control date-field from"
                  v-model="accountChangeFromDate"
                  @click="openDatePicker($event)"
                  @focus="openDatePicker($event)">
                  
                <input type="date"
                  class="form-control date-field to"
                  v-model="accountChangeToDate"
                  @click="openDatePicker($event)"
                  @focus="openDatePicker($event)">
              </div>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="accountChangeType">
            <option value="">{{ t.alltype }}</option>
            <option v-for="t in accountChangeTypes" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="walletTypeList">
            <option value="">{{ t.wallettype }}</option>
            <option v-for="t in walletTypeLists" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="statusType">
            <option value="">-</option>
            <option v-for="t in statusTypes" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadAccountChange">{{ t.search }}</button>
        </div>
      </div>

      <div v-if="localAccountChange.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
              <!-- <th>{{ t.username }}</th> -->
              <th>{{ t.transid }}</th>
              <th>{{ t.date }}</th>
              <th>{{ t.type }}</th>
              <th>{{ t.wallettype }}</th>
              <th>{{ t.currency }}</th>
              <th>{{ t.balancebefore }}</th>
              <th>{{ t.amount }}</th>
              <th>{{ t.balanceafter }}</th>
              <th>{{ t.descr }}</th>
              <!-- <th>{{ t.campaignname }}</th> -->
              <th>{{ t.status }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localAccountChange" :key="i">
              <!-- <td>{{ row.senderUsername }}</td> -->
              <td>{{ row.transId }}</td>
              <td>{{ row.dateCreate && !row.dateCreate.startsWith('1900-01-01') ? row.dateCreate.split('.')[0].replace('T', ' '): '-' }}</td>
              <td>{{ row.transTypeName }}<br>
                  <!-- {{ row.receiverUsername === '******' ? '' : (row.receiverUsername || '') }} -->
              </td>
              <td>{{ row.walletDescr }}</td>
              <td>{{ row.currencyName }}</td>
              <td>{{ row.balBefore.toFixed(2) }}</td>
              <td>{{ row.amount.toFixed(2) }}<br>
                  <span v-if="row.currencyName == 'MYR'">
                  {{ t.baseamount }}: {{ row.baseAmount }} 
                  ({{ t.baserate }}: {{ row.baseRate }})
                </span>
              </td>
              <td>{{ row.balAfter.toFixed(2) }}</td>
              <td>{{ row.transdescr }}
                <!-- {{ t.vendor }}: {{ row.vendor || '-'  }}<br>
                  {{ t.game }}: {{ row.game || '-'  }}<br>
                  {{ row.campaign || '-' }} -->
              </td>
              <!-- <td>{{ row.campaign || '-' }}</td> -->
              <td>{{ row.statusDescr }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <p v-else class="no-data">{{ t.norecordfound }}</p>
    </div>

     <!-- ===================== ACCOUNT CHANGE TAB ===================== -->
      <div v-else-if="activeTab === 3" class="tab-content">
      <!-- Filters -->
      <div class="row mb-2">
        <div class="col-md-3">
            <div class="date-range-row">
                <input type="date"
                  class="form-control date-field from"
                  v-model="depositWithdrawFromDate"
                  @click="openDatePicker($event)"
                  @focus="openDatePicker($event)">
                  
                <input type="date"
                  class="form-control date-field to"
                  v-model="depositWithdrawToDate"
                  @click="openDatePicker($event)"
                  @focus="openDatePicker($event)">
              </div>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="depositWithdrawType">
            <option value="">{{ t.alltype }}</option>
            <option v-for="t in depositWithdrawTypes" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="statusType">
            <option value="">-</option>
            <option v-for="t in statusTypes" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadDepositWithdraw">{{ t.search }}</button>
        </div>
      </div>

      <div v-if="localDepositWithdraw.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
              <th>{{ t.transid }}</th>
              <th>{{ t.date }}</th>
              <th>{{ t.currency }}</th>
              <th>{{ t.amount }}</th>
              <th>{{ t.type }}</th>
              <th>{{ t.transaction }}</th>
              <th>{{ t.ipaddress }}</th>
              <!-- <th>{{ t.transcode }}</th> -->
              <th>{{ t.status }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localDepositWithdraw" :key="i">
              <td>{{ row.transId }}</td>
              <td>{{ t.datecreate }}: {{ row.dateCreate && !row.dateCreate.startsWith('1900-01-01') ? row.dateCreate.split('.')[0].replace('T', ' '): '-' }}<br>
                  {{ t.daterequest }}: {{ row.dateRequest && !row.dateRequest.startsWith('1900-01-01') ? row.dateRequest.split('.')[0].replace('T', ' '): '-' }}<br>
                  {{ t.dateconfirm }}: {{ row.dateConfirm && !row.dateConfirm.startsWith('1900-01-01') ? row.dateConfirm.split('.')[0].replace('T', ' '): '-' }}
              </td>
              <td>{{ row.currencyName }}</td>
              <td>{{ row.amount.toFixed(2) }}</td>
              <td>{{ row.transTypeName }}</td>
              <td>
                <span v-if="row.transType == 1">
                  {{ t.vendor }}: {{ row.vendor }}<br>
                  {{ t.channeltype }}: {{ row.channelType }}<br>
                  {{ t.transcode }}: {{ row.transCode }}
                </span>
                <span v-else>
                  {{ t.walletbank }}: {{ row.walletBank }}<br>
                  {{ t.bankaccname }}: {{ row.bankAccName }}<br>
                  {{ t.bankaccno }}: {{ row.bankAccNo }}
                </span>
              </td>
              <td>{{ row.remoteIP }}</td>
              <!-- <td>{{ row.transCode }}</td> -->
              <td>{{ row.statusDescr }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <p v-else class="no-data">{{ t.norecordfound }}</p>
    </div>




      <!-- ===================== OTHER TABS ===================== -->
      <div v-else-if="activeTab === 4" class="tab-content">
        <div class="row mb-2">
        <div class="col-md-3">
          <div class="date-range-row">
            <input type="date"
              class="form-control date-field from"
              v-model="memberWalletTransferFromDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
              
            <input type="date"
              class="form-control date-field to"
              v-model="memberWalletTransferToDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">

          </div>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadMemberWalletTransfer">{{ t.search }}</button>
        </div>
      </div>
      <div v-if="localMemberWalletTransfer.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
              <th>{{ t.transid }}</th>
              <th>{{t.datecreate}}</th>
              <!-- <th>{{t.transactiontype}}</th> -->
              <th>{{t.currency}}</th>
              <th>{{t.amount}}</th>
              <th>{{t.sender}}</th>
              <!-- <th>{{t.senderacctype}}</th> -->
              <th>{{t.senderbal}}</th>
              <!-- <th>{{t.senderbalafter}}</th> -->
              <th>{{t.receiver}}</th>
              <!-- <th>{{t.receiveracctype}}</th> -->
              <th>{{t.receiverbal}}</th>
              <!-- <th>{{t.receiverbalafter}}</th> -->
              <th>{{t.status}}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localMemberWalletTransfer" :key="i">
              <td>{{ row.transId }}</td>
              <td>{{ row.dateCreate && !row.dateCreate.startsWith('1900-01-01') ? row.dateCreate.split('.')[0].replace('T', ' '): '-' }}</td>
              <!-- <td>{{ row.transTypeDescr || '-' }}</td> -->
              <td>{{ row.currencyName || '-' }}</td>
              <td>{{ row.amount || '-' }}</td>
              <td>{{t.username}}: {{ row.senderUsername || '-' }}<br>
                  {{t.acctype}}: {{ row.senderAccTypeDescr || '-' }}</td>
              <td>{{t.before}}: {{ row.senderBalBefore || '0' }}<br>
                  {{t.after}}: {{ row.senderBalAfter || '0' }}
              </td>
              <!-- <td>{{ row.senderBalAfter || '0' }}</td> -->
                <td>{{t.username}}: {{ row.receiverUsername || '-' }}<br>
                  {{t.acctype}}: {{ row.receiverAccTypeDescr || '-' }}</td>
              <td>{{t.before}}: {{ row.receiverBalBefore || '0' }}<br>
                  {{t.after}}: {{ row.receiverBalAfter || '0' }}
              </td>
              <td>{{ row.statusDescr || '-' }}</td>
            </tr>
          </tbody>
        </table>
      </div>
        <p v-else class="no-data">{{t.norecordfound}}</p>
      </div>

      <div v-else-if="activeTab === 5" class="tab-content">
      <div class="row mb-2">
        <div class="col-md-3">
          <div class="date-range-row">
            <input type="date"
              class="form-control date-field from"
              v-model="promotionFromDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">   
            <input type="date"
              class="form-control date-field to"
              v-model="promotionToDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
          </div>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadPromotion">{{ t.search }}</button>
        </div>
      </div>
      <div v-if="localPromotion.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
                <th>{{ t.campaignname }}</th>
                <th>{{ t.activityname }}</th>
                <th>{{ t.date }}</th>
                <th>{{ t.turnover }}</th>
                <th>{{ t.transfer }}</th>
                <th>{{ t.game }}</th>
                <th>{{ t.bonus }}</th>
                <th>{{ t.status }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localPromotion" :key="i">
              <td>{{ row.campaignName || '-'}}</td>
              <td>{{ row.activityName || '-'}}</td>
              <td>{{t.datejoin}}: {{ row.dateJoin && !row.dateJoin.startsWith('1900-01-01') ? row.dateJoin.split('.')[0].replace('T', ' '): '-' }}<br>
                  {{t.dateexpiry}}: {{( row.dateExit && !row.dateExit.startsWith('1900-01-01') ? row.dateExit: row.dateExpiry && !row.dateExpiry.startsWith('1900-01-01') ? row.dateExpiry: null)
                                    ? (row.dateExit && !row.dateExit.startsWith('1900-01-01')? row.dateExit: row.dateExpiry).split('.')[0].replace('T', ' '): '-'}}
              </td>
              <td>{{ t.actual }}: {{ row.gameTurnover || '-'}}<br>
                  {{ t.limit }}: {{ row.turnoverLimit || '-'}}
              </td>
              <td>{{ t.in }}: {{ row.transferIn || '-'}}<br>
                {{ t.out }}: {{ row.transferOut || '-'}}
              </td>
              <td>{{ t.gamestake }}: {{ row.gameStake || '-'}}<br>
                  {{ t.gamepayout }}: {{ row.gamePayout || '-'}}<br>
                  {{ t.gameprofit }}: {{ row.gameProfit || '-'}}
              </td>
              <td>{{ row.bonusIn || '-'}}</td>
              <td>{{ row.statusDescr || '-' }}</td>
            </tr>
          </tbody>
        </table>
      </div>
        <p v-else class="no-data">{{ t.norecordfound }}</p>
      </div>

      <div v-else-if="activeTab === 6" class="tab-content">
        <div class="row mb-2">
        <div class="col-md-3">
          <div class="date-range-row">
            <input type="date"
              class="form-control date-field from"
              v-model="memberSessionFromDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
            <input type="date"
              class="form-control date-field to"
              v-model="memberSessionToDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
          </div>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadMemberSession">{{t.search}}</button>
        </div>
      </div>
      <div v-if="localMemberSession.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
                <th>{{t.username}}</th>
                <th>{{t.date}}</th>
                <th>{{t.sessioncode}}</th>
                <th>{{t.clientid}}</th>
                <th>{{t.ipaddress}}</th>
                <th>{{t.useragent}}</th>
                <th>{{t.location}}</th>
                <th>{{t.coordinate}}</th>
                <th>{{t.timezone}}</th>
                <th>{{t.isp}}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localMemberSession" :key="i">
              <td>{{ row.loginUsername }}</td>
              <td>{{ row.date && !row.date.startsWith('1900-01-01') ? row.date.split('.')[0].replace('T', ' '): '-' }}</td>
              <td class="mono">{{ row.sessionCode || '-' }}</td>
              <td>{{ row.clientIdentifier || '-' }}</td>
                <td>{{ row.remoteIPAddr || '-' }}</td>
                <td class="agent" :title="row.remoteAgent" @click="row.showFullAgent = !row.showFullAgent" style="cursor:pointer;">
                  <span v-if="!row.showFullAgent">
                    {{ row.remoteAgent ? row.remoteAgent.slice(0, 40) + '…' : '-' }}
                  </span>
                  <span v-else>
                    {{ row.remoteAgent || '-' }}
                  </span>
                </td>
                <td>{{ row.remoteLocation || '-' }}</td>
                <td>{{ row.remoteCordinate || '-' }}</td>
                <td>{{ row.remoteTimezone || '-' }}</td>
                <td>{{ row.remoteISP || '-' }}</td>
            </tr>
          </tbody>
        </table>
      </div>
        <p v-else class="no-data">{{t.norecordfound}}</p>
      </div>

      <div v-else-if="activeTab === 7" class="tab-content">
        <div class="row mb-2">
        <div class="col-md-3">
          <div class="date-range-row">
            <input type="date"
              class="form-control date-field from"
              v-model="OTPFromDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
            <input type="date"
              class="form-control date-field to"
              v-model="OTPToDate"
              @click="openDatePicker($event)"
              @focus="openDatePicker($event)">
          </div>
        </div>
        <div class="col-md-2">
          <select class="form-control" v-model="OTPType">
            <option value="">-</option>
            <option v-for="t in OTPTypes" :key="t.value" :value="t.value">
              {{ t.text }}
            </option>
          </select>
        </div>
        <div class="col-md-2">
          <button class="btn btn-primary w-100" @click="loadOTP">{{t.search}}</button>
        </div>
      </div>
      <div v-if="localOTP.length" class="session-table-container">
        <table class="session-table">
          <thead>
            <tr>
                <th>{{t.otp}}</th>
                <th>{{t.date}}</th>
                <th>{{t.remark}}</th>
                <th>{{t.clientIdentifier}}</th>
                <th>{{t.ipvnums}}</th>
                <th>{{t.status}}</th>
                <th>{{t.reqcount}}</th>
                <th>{{t.respcount}}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(row, i) in localOTP" :key="i">
              <td><span v-if="row.type === 'M'"><i class="fa fa-address-book"></i></span>
                  <span v-else><i class="fa fa-envelope"></i></span>: {{ row.mobileNoEmail }}<br>
                  {{t.code}}: {{ row.code }}
              </td>
              <td>{{t.dateissue}}: {{ row.dateIssue && !row.dateIssue.startsWith('1900-01-01') ? row.dateIssue.split('.')[0].replace('T', ' '): '-' }}<br>
                  {{t.dateexpiry}}: {{ row.dateExpiry && !row.dateExpiry.startsWith('1900-01-01') ? row.dateExpiry.split('.')[0].replace('T', ' '): '-' }}<br>
                  {{t.dateverify}}: {{ row.dateVerify && !row.dateVerify.startsWith('1900-01-01') ? row.dateVerify.split('.')[0].replace('T', ' '): '-' }}
              </td>
              <td>{{ row.remark || '-' }}</td>
              <td>{{ row.clientIdentifier || '-' }}</td>
              <td>{{ row.iPv4Nums || '-' }}</td>
              <td>{{ row.status || '-' }}</td>
              <td>{{ row.reqCount || '-' }}</td>
              <td>{{ row.respCount || '-' }}</td>
            </tr>
          </tbody>
        </table>
      </div>
        <p v-else class="no-data">{{t.norecordfound}}</p>
      </div>


      <div v-else class="tab-content">
        <p style="text-align:center; color:gray;">{{t.nodatayet}}</p>
      </div>

    </main>

    <footer>
      <slot name="footer">
        <button type="button" class="btn btn-default" @click="closeModal2">{{t.ok}}</button>
      </slot>
    </footer>
  </dialog>
</template>

<script>
    import Currencytable from './Currencytable';
    import axios from 'axios';
    export default {
    name: 'Dialog2',
    components: { currencytable: Currencytable },
    props: {
        // title: String,
        // modalid: { type: String, default: 'myModal' },
        //memberlist: Object,
        title:{
            type: String,
            default: 'My Modal'
        },
        memberlogin: {
            type: Array,
            default: () => [],
        },
        memberwallettransfer: {
            type: Array,
            default: () => [],
        },
        membercommision: {
            type: Array,
            default: () => [],
        },
        memberlist: {
            type: Object,
            required: true,
        },
        subtitle:{
            type: String,
            default: 'Sub'
        },
        modalid: {
            type: String,
            default: 'myModal'
        },
    },

    mounted() {
    // Set default dates: from 30 days ago to today
    const today = new Date();
    const prior30 = new Date();
    const prior14 = new Date();
    const prior7 = new Date();
    prior30.setDate(today.getDate() - 30);
    prior14.setDate(today.getDate() - 14);
    prior7.setDate(today.getDate() - 7);

    this.promotionToDate = today.toISOString().split('T')[0];
    this.promotionFromDate = prior7.toISOString().split('T')[0];

    this.memberSessionToDate = today.toISOString().split('T')[0];
    this.memberSessionFromDate = prior7.toISOString().split('T')[0];

    this.withdrawAccountToDate = today.toISOString().split('T')[0];
    this.withdrawAccountFromDate = prior7.toISOString().split('T')[0];

    this.accountChangeToDate = today.toISOString().split('T')[0];
    this.accountChangeFromDate = prior7.toISOString().split('T')[0];

    this.depositWithdrawToDate = today.toISOString().split('T')[0];
    this.depositWithdrawFromDate = prior7.toISOString().split('T')[0];

    this.memberWalletTransferToDate = today.toISOString().split('T')[0];
    this.memberWalletTransferFromDate = prior7.toISOString().split('T')[0];

    this.OTPToDate = today.toISOString().split('T')[0];
    this.OTPFromDate = prior7.toISOString().split('T')[0];


    // Optional: automatically load member session on modal open
    this.loadMemberSession();
    this.loadPromotion();
    this.loadWithdrawAccount();
    this.loadAccountChange();
    this.loadDepositWithdraw();
    this.loadMemberWalletTransfer();
    this.loadOTP();
  },


    data() {
        return {
        isLoading: false,
        activeTab: 0,
        BASE_URL: baseUrl,
        localMemberLogin: [],
        localMemberWalletTransfer: [],
        memberWalletTransferSearch: '',          // search keyword
        memberWalletTransferFromDate: '',        // filter from date
        memberWalletTransferToDate: '',          // filter to date
        localMemberCommision: [],
        localAccountChange: [],           // stores Account Change records separately
        accountChangeLoaded: false,       // track if already loaded
        accountChangeSearch: '',          // search keyword
        accountChangeFromDate: '',        // filter from date
        accountChangeToDate: '',          // filter to date
        accountChangeType: '',            // filter type
        accountChangeTypes: [
          { value: '$', text: 'Commission' },
          { value: '%', text: 'Rebate' },
          { value: '+', text: 'Activity Bonus' },
          { value: '-', text: 'Fee' },
          { value: '@', text: 'Capital' },
          { value: '0', text: 'Withdraw' },
          { value: '1', text: 'Deposit' },
          { value: '3', text: 'Transfer' },
          { value: 'B', text: 'Bet' },
          { value: 'C', text: 'Check In Bonus' },
          { value: 'D', text: 'Payout (Adjust)' },
          { value: 'E', text: 'Bet (Adjust)' },
          { value: 'G', text: 'Game In' },
          { value: 'H', text: 'Game Out' },
          { value: 'J', text: 'Promo/Bonus/Jackpot' },
          { value: 'K', text: 'Progressive Jackpot' },
          { value: 'P', text: 'Payout' },
          { value: 'R', text: 'Payout (Resettle)' },
          { value: 'T', text: 'Tip (Expenses)' },
          { value: 'V', text: 'Void' },
          { value: 'W', text: 'Wallet (Adjust)' }
        ],
        walletTypeList: '',            // filter type
        walletTypeLists: [
          { value: 'C', text: 'Cash' },
          { value: 'V', text: 'Promotion' }
        ],
        statusType:'',
        statusTypes: [
          { value: '-', text: 'Pending' },
          { value: 'A', text: 'Posted' },
          { value: 'R', text: 'Reversed' },
          { value: 'V', text: 'Voided' },
          { value: 'X', text: 'Rejected' }
        ],
        localDepositWithdraw: [],           
        depositWithdrawLoaded: false,     
        depositWithdrawSearch: '',          
        depositWithdrawFromDate: '',        
        depositWithdrawToDate: '',          
        depositWithdrawType: '',           
        depositWithdrawTypes: [
          { value: '0', text: 'Withdraw' },
          { value: '1', text: 'Deposit' }
        ],
        localWithdrawAccount: [],  
        withdrawAccountSearch: '',    
        withdrawAccountFromDate: '',        
        withdrawAccountToDate: '',  
        localMemberSession: [],  
        memberSessionSearch: '',    
        memberSessionFromDate: '',        
        memberSessionToDate: '',  

        localPromotion: [],  
        promotionSearch: '',    
        promotionFromDate: '',        
        promotionToDate: '',  

        localOTP: [],  
        OTPSearch: '',    
        OTPFromDate: '',        
        OTPToDate: '',  
        OTPType:'',
        OTPTypes: [
          { value: 'E', text: 'Email' },
          { value: 'M', text: 'Mobile No' },
        ],

        };
    },
    watch: {
      memberlist: {
        immediate: true,
        handler(newVal) {
          // whenever a new member is loaded, reset to tab 0
          this.activeTab = 0;
        }
      },

      memberlogin: {
        immediate: true,
        handler(newVal) {
          // Clone and add showFullAgent to each
          this.localMemberLogin = newVal.map(x => ({
            ...x,
            showFullAgent: false
          }));
        }
      },
      activeTab(newTab) {
        if (!this.memberlist?.memberId) return;

        switch (newTab) {
          case 1: // Withdraw Account
            //console.log("loadWithdrawAccount");
            this.loadWithdrawAccount();
            break;
          case 2: // Account Change
            this.loadAccountChange();
            break;
          case 3: // Deposit/Withdraw
            this.loadDepositWithdraw();
            break;
          case 4: // Deposit/Withdraw
            this.loadMemberWalletTransfer();
            break;
          case 5: // Deposit/Withdraw
            this.loadPromotion();
            break;
          case 6: // Deposit/Withdraw
              this.loadMemberSession();
              break;
          case 7: // OTP
              this.loadOTP();
              break;
          // add more tabs if needed
        }
      },


    },
  
    methods: {
        closeModal2() {
          document.querySelector(`#${this.modalid}`).close();
        },
        formatDate(dateString) {
          if (!dateString) return '-';
          return dateString.split('.')[0].replace('T', ' ');
        },
        // ===================== LOAD ACCOUNT CHANGE =====================
        loadAccountChange() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;
          
          //axios.get('/API/GetAccountChange', {
          axios.get(`${baseUrl}/API/GetAccountChange`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.accountChangeFromDate || null,
              dateTo: this.accountChangeToDate || null,
              type: this.accountChangeType || null,
              wallettype: this.walletTypeList || null,
              status: this.statusType || null
            }
          })
          .then(res => {
            this.localAccountChange = res.data || [];  // store in separate list
            //console.log('✅ Account Change loaded:', this.localAccountChange);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

        loadDepositWithdraw() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;
          
          //axios.get('/API/GetDepositWithdraw', {
          axios.get(`${baseUrl}/API/GetDepositWithdraw`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.depositWithdrawFromDate || null,
              dateTo: this.depositWithdrawToDate || null,
              type: this.depositWithdrawType || null,
              status: this.statusType || null
            }
          })
          .then(res => {
            this.localDepositWithdraw = res.data || [];  // store in separate list
            //console.log('✅ Deposit Withdraw loaded:', this.localDepositWithdraw);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

        loadWithdrawAccount() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;

          //axios.get('/API/GetWithdrawAccount', {
          axios.get(`${baseUrl}/API/GetWithdrawAccount`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.withdrawAccountFromDate || null,
              dateTo: this.withdrawAccountToDate || null,
            }
          })
          .then(res => {
            this.localWithdrawAccount = res.data || [];  // store in separate list
            //console.log('✅ Withdraw Account loaded:', this.localWithdrawAccount);
            //console.log(baseUrl);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

        closeModal2() {
          document.querySelector(`#${this.modalid}`).close();
        },

        loadMemberSession() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;

          axios.get(`${baseUrl}/API/GetMemberSession2`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.memberSessionFromDate || null,
              dateTo: this.memberSessionToDate || null,
            }
          })
          .then(res => {
            this.localMemberSession = (res.data || []).map(x => ({
              ...x,
              showFullAgent: false
            }));
            //console.log('✅ Member Session loaded:', this.localMemberSession);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

        openDatePicker(event) {
          const input = event.target;
          // wrap in setTimeout to avoid NotAllowedError
          // if (typeof input.showPicker === 'function') {
          //   input.showPicker(); // must be called directly inside the click handler
          // }
        },

      loadPromotion() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;

          //axios.get('/API/GetWithdrawAccount', {
          axios.get(`${baseUrl}/API/GetPromotionRecord`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.promotionFromDate || null,
              dateTo: this.promotionToDate || null,
            }
          })
          .then(res => {
            this.localPromotion = res.data || [];  // store in separate list
            //console.log('✅ Promotion loaded:', this.localPromotion);
            //console.log(baseUrl);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

        loadMemberWalletTransfer() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;

          //axios.get('/API/GetWithdrawAccount', {
          axios.get(`${baseUrl}/API/GetWalletTransfer`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.memberWalletTransferFromDate || null,
              dateTo: this.memberWalletTransferToDate || null,
            }
          })
          .then(res => {
            this.localMemberWalletTransfer = res.data || [];  // store in separate list
            //console.log('✅ Wallet Transfer loaded:', this.localMemberWalletTransfer);
            //console.log(baseUrl);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },
        htmlDecode(input) {
          const doc = new DOMParser().parseFromString(input, "text/html");
          return doc.documentElement.textContent;
        },

        loadOTP() {
          if (!this.memberlist?.memberId) return;

          this.isLoading = true;

          //axios.get('/API/GetWithdrawAccount', {
          axios.get(`${baseUrl}/API/GetOTPRecord`, {
            params: {
              memberId: this.memberlist.memberId, 
              dateFrom: this.OTPFromDate || null,
              dateTo: this.OTPToDate || null,
              type: this.OTPType || null,
            }
          })
          .then(res => {
            this.localOTP = res.data || [];  // store in separate list
            //console.log('✅ OTP loaded:', this.localOTP);
            //console.log(baseUrl);
          })
          .catch(err => {
            console.error(err);
            alert('Failed to load account change');
          })
          .finally(() => {
            this.isLoading = false;
          });
        },

    },


    computed: {
      t() {
        return window.i18n || {};
      },

      tabs() {
        return [
            this.htmlDecode(this.$t.memberinfo),
            this.htmlDecode(this.$t.withdrawaccount),
            this.htmlDecode(this.$t.accountchange),
            this.htmlDecode(this.$t.depositwithdraw),
            this.htmlDecode(this.$t.transferrecord),
            this.htmlDecode(this.$t.promotionrecord),
            this.htmlDecode(this.$t.loginlogs),
            this.htmlDecode(this.$t.otprecord)
        ];
      },

      filteredAccountChange() {
        if (!this.accountChangeSearch) {
          return this.localAccountChange;
        }

        const keyword = this.accountChangeSearch.toLowerCase();

        return this.localAccountChange.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredDepositWithdraw() {
        if (!this.depositWithdrawSearch) {
          return this.localDepositWithdraw;
        }

        const keyword = this.depositWithdrawSearch.toLowerCase();

        return this.localDepositWithdraw.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredMemberSession() {
        if (!this.memberSessionSearch) {
          return this.localMemberSession;
        }

        const keyword = this.memberSessionSearch.toLowerCase();

        return this.localMemberSession.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredPromotion() {
        if (!this.promotionSearch) {
          return this.localPromotion;
        }

        const keyword = this.promotionSearch.toLowerCase();

        return this.localPromotion.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredWithdrawAccount() {
        if (!this.withdrawAccountSearch) {
          return this.localWithdrawAccount;
        }

        const keyword = this.withdrawAccountSearch.toLowerCase();

        return this.localWithdrawAccount.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredMemberWalletTransfer() {
        if (!this.memberWalletTransferSearch) {
          return this.localMemberWalletTransfer;
        }

        const keyword = this.memberWalletTransferSearch.toLowerCase();

        return this.localMemberWalletTransfer.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      },

      filteredOTP() {
        if (!this.OTPSearch) {
          return this.localOTP;
        }

        const keyword = this.OTPSearch.toLowerCase();

        return this.localOTP.filter(r =>
          Object.values(r).some(v =>
            String(v).toLowerCase().includes(keyword)
          )
        );
      }
    },

    };
</script>

<style scoped>
    .member-info-grid {
    display: flex;
    gap: 20px;
    }
    .left-col, .right-col {
    flex: 1;
    display: flex;
    flex-direction: column;
    gap: 15px;
    }
    .info-card {
    border: 1px solid #ddd;
    border-radius: 6px;
    background: #fff;
    box-shadow: 0 1px 3px rgba(0,0,0,0.05);
    }
    .card-header {
    background: #f9f9f9;
    padding: 6px 10px;
    font-weight: 600;
    border-bottom: 1px solid #eee;
    }
    .card-body {
    padding: 10px;
    }
    .info-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 3px 0;
    font-size: 13px;
    }
    .label {
    color: #333;
    font-weight: 500;
    }
    .value {
    color: #555;
    text-align: right;
    }
    .value.on {
    color: green;
    }
    .value.off {
    color: red;
    }
    /* .remark-box {
    width: 100%;
    min-height: 40px;
    resize: none;
    border: 1px solid #ccc;
    border-radius: 4px;
    padding: 5px;
    background: #f9f9f9;
    } */
    .info-row.remark {
    flex-direction: column; /* stack label above textarea */
    align-items: flex-start; /* optional */
    }

    .info-row.remark .label {
    margin-bottom: 5px; /* space between label and textarea */
    }

    .info-row.remark .value {
    width: 100%; /* make textarea span full column width */
    }

    .remark-box {
    width: 100%;
    }
    .tab-container {
    display: flex;
    border-bottom: 2px solid #ccc;
    margin-bottom: 15px;
    }
    .tab-button {
    background: #f5f5f5;
    border: none;
    padding: 10px 15px;
    cursor: pointer;
    margin-right: 2px;
    font-weight: 500;
    }
    .tab-button.active {
    background: #007bff;
    color: white;
    }
    .tab-content {
    padding-top: 10px;
    }

    .dialog-container {
    width: 90vw;
    height: 90vh;
    max-width: 90vw;
    max-height: 90vh;
    margin: auto;
    border-radius: 8px;
    border: 1px solid #ccc;
    overflow: auto;
    background: #fff;
    padding: 20;
    }

    .dialog-container::backdrop {
    background: rgba(0,0,0,0.4);
    }

    .dialog-container footer {
    display: flex;
    justify-content: flex-end;
    padding: 10px;
    }

    .session-table-container {
      overflow-x: auto;
      background: #fff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.05);
      margin-top: 10px;
    }

    .session-table {
      width: 100%;
      border-collapse: collapse;
      min-width: 1000px;
      font-size: 13px;
    }

    .session-table th {
      background-color: #f8f9fa;
      text-align: left;
      padding: 10px 8px;
      color: #444;
      font-weight: 600;
      border-bottom: 2px solid #e5e5e5;
      white-space: nowrap;
    }

    .session-table td {
      padding: 8px;
      border-bottom: 1px solid #eee;
      color: #555;
      vertical-align: top;
    }

    .session-table td.mono {
      font-family: monospace;
    }

    .session-table td.agent {
      max-width: 300px;
      word-break: break-word;
      color: #666;
    }

    .session-table tr:hover {
      background-color: #f6f8fa;
      transition: background 0.2s;
    }

    .status-active {
      color: #28a745;
      font-weight: bold;
    }

    .status-inactive {
      color: #dc3545;
      font-weight: bold;
    }

    .no-data {
      text-align: center;
      color: gray;
      margin-top: 20px;
    }
    .agent {
      cursor: pointer;
      word-break: break-word;
    }
    .agent:hover {
      background: #f9f9f9;
    }

    .date-range-row {
      display: flex;
      align-items: center;
      width: 100%;
      gap: 0; /* remove spacing between inputs */
    }

    .date-field {
      height: 38px;
      border: 1px solid #ced4da;
      background-color: white;
      padding: 0 10px;
    }

    /* Rounded corners like your flatpickr */
    .date-field.from {
      border-top-left-radius: 4px;
      border-bottom-left-radius: 4px;
      border-right: none; /* remove inner border */
    }

    .date-field.to {
      border-top-right-radius: 4px;
      border-bottom-right-radius: 4px;
    }
.header-row {
  display: flex;           /* make it a flex container */
  justify-content: space-between; /* title left, button right */
  align-items: center;     /* vertically center them */
  margin-bottom: 15px;
}

.dialog-title {
  margin: 0;
  font-size: 1.2rem;
}

.close-top {
  background: transparent;
  border: none;
  font-size: 24px;
  font-weight: bold;
  cursor: pointer;
  color: #555;
}

.close-top:hover {
  color: red;
}


</style>
