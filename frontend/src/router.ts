import { createRouter, createWebHistory } from 'vue-router'
import HomePage from './pages/HomePage.vue'
import TransactionPage from './pages/TransactionPage.vue'
import AnalyticsPage from './pages/AnalyticsPage.vue'
import TransactionDetailPage from './pages/TransactionDetailPage.vue'
import MerchantPage from './pages/MerchantPage.vue'
import AnalyticsAveragePage from './pages/AnalyticsAveragePage.vue'
import AnalyticsTotalPage from './pages/AnalyticsTotalPage.vue'

export const router = createRouter({
    history: createWebHistory(),
    routes: [
        {path: '/', component: HomePage},
        {path: '/transactions', component: TransactionPage},
        {path: '/transactions/:id', component: TransactionDetailPage, props: true},
        {path: '/analytics', component: AnalyticsPage},
        {path: '/merchants', component: MerchantPage}
        {path: '/analytics', component: AnalyticsPage},
        {path: '/analytics/average', component: AnalyticsAveragePage},
        {path: '/analytics/total', component: AnalyticsTotalPage}
    ]
})