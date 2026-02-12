<template>
    <div>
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
                <tr v-for="c in items" :key="c.cryptoCode">
                    <td>{{ c.crypto }}</td>
                    <td>{{ c.amount }}</td>
                    <td>{{ c.money }}</td>
                </tr>
            </tbody>
        </table>

        <p v-else>Cargando...</p>

        <h3>Total: {{ total }}</h3>
    </div>
</template>

<script setup>
    import { onMounted, ref } from "vue";
    import { getPortfolio } from "../services/portfolio.service";

    const items = ref([]);
    const total = ref(0);

    onMounted(async () => {
        const res = await getPortfolio();

        items.value = res.data.filter(x => x.crypto);
        const totalObj = res.data.find(x => x.total !== undefined);
        total.value = totalObj ? totalObj.total : 0;
    });
</script>

