<script setup>
    import HelloWorld from './components/HelloWorld.vue'
</script>

<template>
    
    <nav>
        <router-link to="/">Historial</router-link> |
        <router-link to="/new">Nueva</router-link> |
        <router-link to="/portfolio">Portfolio</router-link>
    </nav>

    <div class="container">
        <router-view />
    </div>

</template>



<style scoped>
    .logo {
        height: 6em;
        padding: 1.5em;
        will-change: filter;
        transition: filter 300ms;
    }

        .logo:hover {
            filter: drop-shadow(0 0 2em #646cffaa);
        }

        .logo.vue:hover {
            filter: drop-shadow(0 0 2em #42b883aa);
        }
</style>

