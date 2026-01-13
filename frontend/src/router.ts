import { createRouter, createWebHistory } from 'vue-router'
import HomePage from './pages/HomePage.vue'
import TransactionPage from './pages/TransactionPage.vue'
import AnalyticsPage from './pages/AnalyticsPage.vue'
import TransactionDetailPage from './pages/TransactionDetailPage.vue'
import MerchantPage from './pages/MerchantPage.vue'

export const router = createRouter({
    history: createWebHistory(),
    routes: [
        {path: '/', component: HomePage},
        {path: '/transactions', component: TransactionPage},
        {path: '/transactions/:id', component: TransactionDetailPage, props: true},
        {path: '/analytics', component: AnalyticsPage}
        {path: '/analytics', component: AnalyticsPage},
        {path: '/merchants', component: MerchantPage}
    ]
})