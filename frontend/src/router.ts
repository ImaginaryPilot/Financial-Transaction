import { createRouter, createWebHistory } from 'vue-router'
import HomePage from './pages/HomePage.vue'
import TransactionPage from './pages/TransactionPage.vue'
import AnalyticsPage from './pages/AnalyticsPage.vue'

export const router = createRouter({
    history: createWebHistory(),
    routes: [
        {path: '/', component: HomePage},
        {path: '/transactions', component: TransactionPage},
        {path: '/analytics', component: AnalyticsPage}
    ]
})