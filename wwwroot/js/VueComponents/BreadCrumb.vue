<template>
    <!-- Content Header (Page header) -->
    <section class="content-header">
        <div class="container-fluid" v-cloak>
            <div class="row mb-2">
                <div class="col-sm-6">
                    <h1>{{ title }}</h1>
                </div>
                <div class="col-sm-6">
                    <ol class="breadcrumb float-sm-right">
                        <li v-for="content in contentobj" 
                            v-bind:key="content.contentId" 
                            :class="content.isActive ? 'breadcrumb-item active' : 'breadcrumb-item'"
                        >
                        <a :href="baseURL + '' + content.url" v-html="content.isActive ? '<strong>' + content.name +'</strong>' : content.name ">
                        </a>
                        </li>
                    </ol>
                </div>
            </div>
        </div><!-- /.container-fluid -->
    </section>
</template>
  
    <script>
        export default {
            props: {
                title: {
                    type: String,
                    default: 'Default Title'
                },
                contentobj: {
                    type: Array,
                    default: () => {}
                }
            },
  
            data() {
                return {
                    baseURL: baseUrl,
                    messageContent: ''
                }
            },
        }
    </script>