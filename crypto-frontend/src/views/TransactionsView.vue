<template>
    <div>
        <h2>Historial de transacciones</h2>

        <router-link to="/new">
            <button>Nueva transaccion</button>
        </router-link>

        <table v-if="transactions.length">
            <thead>
                <tr>
                    <th>Crypto</th>
                    <th>Accion</th>
                    <th>Cantidad</th>
                    <th>Dinero</th>
                    <th>Fecha</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="t in transactions" :key="t.id" :class="t.action">
                    <td>{{ t.cryptoCode }}</td>
                    <td>{{ t.action === "purchase" ? "Compra" : "Venta" }}</td>
                    <td>{{ t.cryptoAmount }}</td>
                    <td>
                      {{ t.money.toLocaleString("es-AR", {
                        style: "currency",
                        currency: "ARS"
                      }) }}
                    </td>
                    <td>{{ new Date(t.datetime).toLocaleString() }}</td>
                    <td>
                        <button @click="goEdit(t.id)">Editar</button>
                        <button class="danger" @click="remove(t.id)">Borrar</button>
                    </td>
                </tr>
            </tbody>
        </table>

        <p v-else>No hay transacciones registradas</p>
    </div>
</template>

<script setup>
import { onMounted, ref } from "vue";
import { getTransactions } from "../services/transactions.service";
import { useRouter } from "vue-router";
import { deleteTransaction } from "../services/transactions.service";

    const router = useRouter();

    const goEdit = (id) => {
        router.push(`/edit/${id}`);
    };

    const remove = async (id) => {
        if (!confirm("�Seguro que quer�s borrar?")) return;
        await deleteTransaction(id);
        transactions.value = transactions.value.filter(t => t.id !== id);
    };

const transactions = ref([]);

onMounted(async () => {
  const res = await getTransactions();
  transactions.value = res.data;
});
</script>

