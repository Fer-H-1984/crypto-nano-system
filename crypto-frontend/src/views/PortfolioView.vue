<template>
    <div class="card">
        <h2>Portfolio</h2>

        <table v-if="items.length">
            <thead>
                <tr>
                    <th>Crypto</th>
                    <th>Cantidad</th>
                    <th>Valor ARS</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="c in items" :key="c.crypto">
                    <td>{{ c.crypto }}</td>
                    <td>{{ c.amount }}</td>
                    <td>
                        {{ c.money.toLocaleString("es-AR", {
                            style: "currency",
                            currency: "ARS"
                        }) }}
                    </td>
                </tr>
            </tbody>
        </table>

        <p v-else>Cargando...</p>

        <h3>
            Total:
            {{ total.toLocaleString("es-AR", {
                style: "currency",
                currency: "ARS"
            }) }}
        </h3>

        <canvas id="portfolioChart" v-if="items.length"></canvas>
    </div>
</template>

<script setup>
import { onMounted, ref, nextTick } from "vue";
import { getPortfolio } from "../services/portfolio.service";
import Chart from "chart.js/auto";

const items = ref([]);
const total = ref(0);

onMounted(async () => {
    const res = await getPortfolio();

    items.value = res.data.assets;
    total.value = res.data.total;

    await nextTick();

    if (items.value.length) {
        const ctx = document.getElementById("portfolioChart");

        new Chart(ctx, {
    type: "bar",
    data: {
        labels: items.value.map(i => i.crypto.toUpperCase()),
        datasets: [{
            label: "Valor en ARS",
            data: items.value.map(i => Number(i.money)),
            backgroundColor: ["#36A2EB", "#FF6384", "#FFCE56"]
        }]
    },
    options: {
        scales: {
            y: {
                beginAtZero: true
            }
        }
    }
});
    }
});
</script>