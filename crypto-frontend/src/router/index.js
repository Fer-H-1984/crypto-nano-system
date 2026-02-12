import { createRouter, createWebHistory } from "vue-router";
import TransactionsView from "../views/TransactionsView.vue";
import TransactionFormView from "../views/TransactionFormView.vue";
import PortfolioView from "../views/PortfolioView.vue";

const routes = [
    { path: "/", component: TransactionsView },
    { path: "/new", component: TransactionFormView },
    { path: "/edit/:id", component: TransactionFormView },
    { path: "/portfolio", component: PortfolioView }
];

export default createRouter({
    history: createWebHistory(),
    routes
});
