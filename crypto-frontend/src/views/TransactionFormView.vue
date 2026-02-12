<template>
    <div class="card">
        <h2>{{ isEdit ? "Editar transaccion" : "Nueva transaccion" }}</h2>

        <form @submit.prevent="save">
            <label>Tipo</label>
            <select v-model="form.action">
                <option value="purchase">Compra</option>
                <option value="sale">Venta</option>
            </select>

            <label>Criptomoneda</label>
            <select v-model="form.cryptoCode">
                <option value="btc">Bitcoin (BTC)</option>
                <option value="eth">Ethereum (ETH)</option>
                <option value="usdc">USDC</option>
            </select>

            <label>Cantidad</label>
            <input v-model.number="form.cryptoAmount"
                   type="number"
                   step="0.00001" />

            <label>Fecha</label>
            <input v-model="form.datetime" type="datetime-local" />

            <button class="primary">Guardar</button>
        </form>
    </div>
</template>

<script setup>
    import { reactive, onMounted } from "vue";
    import { useRoute, useRouter } from "vue-router";
    import {
        createTransaction,
        getTransactionById,
        updateTransaction
    } from "../services/transactions.service";

    const route = useRoute();
    const router = useRouter();

    const isEdit = !!route.params.id;

    const form = reactive({
        cryptoCode: "btc",
        action: "purchase",
        cryptoAmount: 0,
        datetime: ""
    });

    onMounted(async () => {
        if (isEdit) {
            const res = await getTransactionById(route.params.id);

            form.cryptoCode = res.data.cryptoCode;
            form.action = res.data.action;
            form.cryptoAmount = res.data.cryptoAmount;
            form.datetime = res.data.datetime?.slice(0, 16);
        }
    });

    const save = async () => {
        if (form.cryptoAmount <= 0) {
            alert("La cantidad debe ser mayor a 0");
            return;
        }

        if (!form.datetime) {
            alert("Tenés que ingresar una fecha");
            return;
        }


        const payload = {
            cryptoCode: form.cryptoCode,
            cryptoAmount: form.cryptoAmount,
            action: form.action,
            dateTime: form.datetime
        };



        if (isEdit) {
            await updateTransaction(route.params.id, payload);
        } else {
            await createTransaction(payload);
        }

        router.push("/");
    };
</script>
