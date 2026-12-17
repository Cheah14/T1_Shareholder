const path = require('path');
const webpack = require('webpack')
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const VueLoaderPlugin = require('vue-loader/lib/plugin');

module.exports = {
    cache: {
      type: 'filesystem',
      buildDependencies: {
        config: [__filename], // config is now a build dependency
      },
    },
    entry:
    {
      main: ['./wwwroot/js/src/main.js', './wwwroot/css/site.scss'],
      login: ['./wwwroot/js/src/login/login.js'],
      agentIndex: ['./wwwroot/js/src/agent/index.js'],
      memberIndex: ['./wwwroot/js/src/member/index.js'],
      memberEdit: ['./wwwroot/js/src/member/edit.js'],
      memberInsert: ['./wwwroot/js/src/member/insert.js'],
      memberRankIndex: ['./wwwroot/js/src/memberRank/index.js'],
      memberRankEdit: ['./wwwroot/js/src/memberRank/edit.js'],
      referralSettingIndex:['./wwwroot/js/src/ReferralSetting/index.js'],
      referralSettingEdit:['./wwwroot/js/src/ReferralSetting/edit.js'],
      referralSettingInsert:['./wwwroot/js/src/ReferralSetting/insert.js'],
      LanguageIndex:['./wwwroot/js/src/Language/index.js'],
      LanguageEdit:['./wwwroot/js/src/Language/edit.js'],
      messageSettingIndex:['./wwwroot/js/src/MessageSetting/index.js'],
      messageSettingInsert:['./wwwroot/js/src/MessageSetting/insert.js'],
      messageSettingEdit:['./wwwroot/js/src/MessageSetting/edit.js'],
      memberwalletSettingIndex:['./wwwroot/js/src/MemberWalletSetting/index.js'],
      memberwalletSettingEdit:['./wwwroot/js/src/MemberWalletSetting/edit.js'],
      memberwalletSettingInsert:['./wwwroot/js/src/MemberWalletSetting/insert.js'],
      currencyIndex:['./wwwroot/js/src/Currency/index.js'],
      currencyEdit:['./wwwroot/js/src/Currency/edit.js'],
      currencyInsert:['./wwwroot/js/src/Currency/insert.js'],
      transferWithdraw:['./wwwroot/js/src/Transfer/transferwithdraw.js'],
      transferDeposit:['./wwwroot/js/src/Transfer/transferdeposit.js'],
      withdrawDetail:['./wwwroot/js/src/Transfer/withdrawdetail.js'],
      depositDetail:['./wwwroot/js/src/Transfer/depositdetail.js'],
      bankManagementIndex:['./wwwroot/js/src/BankManagement/index.js'],
      bankManagementEdit:['./wwwroot/js/src/BankManagement/edit.js'],
      bankManagementInsert:['./wwwroot/js/src/BankManagement/insert.js'],
      loginLogIndex:['./wwwroot/js/src/LoginLog/index.js'],
      memberBalanceIndex:['./wwwroot/js/src/MemberBalance/index.js'],
      bankCardListing:['./wwwroot/js/src/BankCardListing/index.js'],
      walletDepositAddress:['./wwwroot/js/src/WalletAddress/walletdepositaddress.js'],
      walletWithdrawAddress:['./wwwroot/js/src/WalletAddress/walletwithdrawaddress.js'],
      manualTransferIndex:['./wwwroot/js/src/ManualTransfer/index.js'],
      manualTransferInsert:['./wwwroot/js/src/ManualTransfer/insert.js'],
      cryptoDepositListing:['./wwwroot/js/src/CryptoListing/cryptodepositlisting.js'],
      cryptoWithdrawListing:['./wwwroot/js/src/CryptoListing/cryptowithdrawlisting.js'],
      cryptoWithdrawalDetail:['./wwwroot/js/src/CryptoListing/cryptowithdrawaldetail.js'],
      announcementIndex:['./wwwroot/js/src/Announcement/index.js'],
      announcementInsert:['./wwwroot/js/src/Announcement/insert.js'],
      announcementEdit:['./wwwroot/js/src/Announcement/edit.js'],
      gameSettingIndex:['./wwwroot/js/src/GameSetting/index.js'],
      gameSettingEdit:['./wwwroot/js/src/GameSetting/edit.js'],
      gameSettingPreset:['./wwwroot/js/src/GameSetting/preset.js'],
      gameSettingAdvanced:['./wwwroot/js/src/GameSetting/advanced.js'],
      gameSettingAdvancedInsert:['./wwwroot/js/src/GameSetting/advancedInsert.js'],
      transactionDetailsIndex:['./wwwroot/js/src/TransactionDetails/index.js'],
      gameStakeListIndex:['./wwwroot/js/src/GameStakeList/index.js'],
      gameResultListIndex:['./wwwroot/js/src/GameResultList/index.js'],
      turnOverDetailsIndex:['./wwwroot/js/src/TurnOverDetails/index.js'],
      rebateDetailsIndex:['./wwwroot/js/src/RebateDetails/index.js'],
      referralListIndex:['./wwwroot/js/src/ReferralList/index.js'],
      referralListmemberIndex:['./wwwroot/js/src/ReferralList/memberindex.js'],
      referralListTeamReport:['./wwwroot/js/src/ReferralList/teamreport.js'],
      memberReportIndex:['./wwwroot/js/src/MemberReport/index.js'],
      gameReportIndex:['./wwwroot/js/src/GameReport/index.js'],
      globalReportIndex:['./wwwroot/js/src/GlobalReport/index.js'],
      gameCategoryReportIndex:['./wwwroot/js/src/GameCategoryReport/index.js'],
      firstRechargeReportIndex:['./wwwroot/js/src/FirstRechargeReport/index.js'],
      customerDamageInquiryIndex:['./wwwroot/js/src/CustomerDamageInquiry/index.js'],
      userProfileIndex:['./wwwroot/js/src/UserProfile/index.js'],
      siteSettingIndex:['./wwwroot/js/src/SiteSetting/index.js'],
      commissionDetailsIndex:['./wwwroot/js/src/CommissionDetails/index.js'],
      commissionDetailsDetails:['./wwwroot/js/src/CommissionDetails/details.js'],
      agentWinLoss:['./wwwroot/js/src/Report/agentWinLoss.js'],
      memberWinLoss:['./wwwroot/js/src/Report/memberWinLoss.js'],
      memberTransactionList:['./wwwroot/js/src/Report/membertransactionlist.js'],
      gameTransactionList:['./wwwroot/js/src/Report/gametransactionlist.js'],
      gameIndex:['./wwwroot/js/src/Game/index.js'],
      gameCategoryIndex:['./wwwroot/js/src/GameCategory/index.js'],
      gameVendorIndex:['./wwwroot/js/src/GameVendor/index.js'],
      settingBannerIndex:['./wwwroot/js/src/SettingBanner/index.js'],
      settingBannerInsert:['./wwwroot/js/src/SettingBanner/insert.js'],
      settingBannerEdit:['./wwwroot/js/src/SettingBanner/edit.js'],
      walletTransferLogIndex:['./wwwroot/js/src/WalletTransferLog/index.js'],
      profirandlossReport:['./wwwroot/js/src/Report/profitandloss.js'],
      homeIndex:['./wwwroot/js/src/Home/index.js'],
      riskTagIndex:['./wwwroot/js/src/RiskTag/index.js'],
      riskTagInsert:['./wwwroot/js/src/RiskTag/insert.js'],
      riskTagEdit:['./wwwroot/js/src/RiskTag/edit.js'],
      walletAdminVerificationDepositIndex:['./wwwroot/js/src/WalletAdminVerification/indexDeposit.js'],
      walletAdminVerificationWithdrawIndex:['./wwwroot/js/src/WalletAdminVerification/indexWithdraw.js'],
      walletAdminVerificationDepositEdit:['./wwwroot/js/src/WalletAdminVerification/editDeposit.js'],
      walletAdminVerificationWithdrawEdit:['./wwwroot/js/src/WalletAdminVerification/editWithdraw.js'],
      promotionIndex:['./wwwroot/js/src/Promotion/index.js'],
      promotionInsert:['./wwwroot/js/src/Promotion/insert.js'],
      promotionEdit:['./wwwroot/js/src/Promotion/edit.js'],
      gameproviderIndex:['./wwwroot/js/src/GameProvider/index.js'],
      dailyProfitLoss:['./wwwroot/js/src/Report/dailyprofitloss.js'],
      memberGroupIndex:['./wwwroot/js/src/MemberGroup/index.js'],
      memberGroupEdit:['./wwwroot/js/src/MemberGroup/edit.js'],
      agentAgentIndex: ['./wwwroot/js/src/AgentAgent/index.js'],
      agentmemberIndex: ['./wwwroot/js/src/AgentMember/index.js'],
      agentmemberEdit: ['./wwwroot/js/src/AgentMember/edit.js'],
      agentmemberInsert: ['./wwwroot/js/src/AgentMember/insert.js'],
      agentFirstRechargereportIndex: ['./wwwroot/js/src/AgentFirstRechargeReport/index.js'],
      agentMmeberBalanceIndex: ['./wwwroot/js/src/AgentMemberBalance/index.js'],
      agentMemberreportIndex: ['./wwwroot/js/src/AgentMemberReport/index.js'],
      agentwalletTransferLogIndex: ['./wwwroot/js/src/AgentWalletTransferLog/index.js'],
      agentAgentWinLoss: ['./wwwroot/js/src/Report/agentAgentWinLoss.js'],
      agentGameTransactionList: ['./wwwroot/js/src/Report/agentGameTransactionList.js'],
      agentMemberTransactionHistory: ['./wwwroot/js/src/Report/agentMemberTransactionHistory.js'],
      agentMemberWinLoss: ['./wwwroot/js/src/Report/agentMemberWinLoss.js'],
      agentProfitAndLoss: ['./wwwroot/js/src/Report/agentProfitAndLoss.js'],
      agentDailyProfitAndLoss: ['./wwwroot/js/src/Report/agentDailyProfitLoss.js'],
      dailyProfitLossReport: ['./wwwroot/js/src/Report/dailyProfitLossReport.js'],
      transferUserProfile: ['./wwwroot/js/src/UserProfile/transfer.js'],
      agentdailyProfitLossReport: ['./wwwroot/js/src/Report/agentDailyProfitLossReport.js'],
      luckySpinIndex:['./wwwroot/js/src/LuckySpin/index.js'],
      luckySpinEdit:['./wwwroot/js/src/LuckySpin/edit.js'],
      dailyProfitLossAdmin: ['./wwwroot/js/src/Report/dailyprofitandlossadmin.js'],
      emailOTP:['./wwwroot/js/src/OTP/emailotp.js'],
      mobilephoneOTP:['./wwwroot/js/src/OTP/mobilephoneotp.js'],
      promoCheckInSetting:['./wwwroot/js/src/PromoCheckInSetting/index.js'],
      promoCheckInSettingEdit:['./wwwroot/js/src/PromoCheckInSetting/edit.js'],
      campaignContributorIndex:['./wwwroot/js/src/CampaignContributor/index.js'],
      masterTransactionLedger: ['./wwwroot/js/src/Report/masterTransactionLedger.js'],
      gameBetDetail: ['./wwwroot/js/src/Report/gameBetDetail.js'],
      topGameAnalysis: ['./wwwroot/js/src/Report/topGameAnalysis.js'],
      providerPerformanceReport: ['./wwwroot/js/src/Report/providerPerformanceReport.js'],
      platformDailyOverallPerformance: ['./wwwroot/js/src/Report/platformDailyOverallPerformance.js'],
      agentTransfer: ['./wwwroot/js/src/AgentTransfer/index.js'],
      agentdailyProfitRangeReport: ['./wwwroot/js/src/Report/agentDailyProfitRangeReport.js'],
      policy: ['./wwwroot/js/src/Policy/index.js'],
      agentConvert: ['./wwwroot/js/src/AgentConvert/index.js'],
      popUpProfitandLoss: ['./wwwroot/js/src/Report/popupProfitAndLoss.js'],
      agentAdjustmentReport: ['./wwwroot/js/src/AgentAdjustmentCredit/index.js'],
      agentLeaderboard: ['./wwwroot/js/src/AgentLeaderboard/index.js'],
    }, 
    output: {
      filename: '[name].bundle.js',
      path: path.resolve(__dirname, 'wwwroot/dist'), // Replace with the desired output directory
      library: '[name]',
      libraryExport: 'default',
      libraryTarget: 'umd',
      publicPath: './'
    },
    module: {
        rules: [
            {
                test: /\.js$/,
                exclude: /node_modules/,
                use: {
                    loader: "babel-loader"
                },

            },
            {
              test: /\.s[ac]ss$/i,
              include: [
                path.resolve(__dirname, './wwwroot/css/site.scss')
              ],
              use: [MiniCssExtractPlugin.loader, "css-loader", "sass-loader"],
            },
            {
              test: /\.vue$/,
              loader: 'vue-loader'
            },
            {
              test: /\.css$/,
              use: ['vue-style-loader', 'css-loader']
            },
        ]
    },
    resolve: {
        alias: {
            'vue$': 'vue/dist/vue.esm.js'
        },
        extensions: ['*', '.js', '.vue', '.json', '.cshtml']
    },
    // Add more configuration options as needed
    plugins: [
        // fix "process is not defined" error:
        new webpack.DefinePlugin({
          'process.env.NODE_ENV': JSON.stringify('development')
        }),
        new MiniCssExtractPlugin({
          filename: '[name].bundle.css',
        }),
        new VueLoaderPlugin()
      ]
  };