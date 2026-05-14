<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">商品采购信息</view>
      </view>

      <view class="card">
        <view class="card-title">可采购商品</view>
        <view class="table-panel">
          <view class="table-head seller-source-table">
            <view>生产批次</view>
            <view>商品名称</view>
            <view>生产商</view>
            <view>规格</view>
            <view>合格在库数量</view>
            <view class="seller-source-table__ops-head">操作</view>
          </view>
          <view v-if="sources.length === 0" class="table-row seller-source-table">
            <view class="table-cell--strong">暂无可采购商品</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>
          <view v-for="item in sources" :key="item.productStockId" class="table-row seller-source-table">
            <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
            <view>{{ item.productName }}</view>
            <view>{{ item.producerName }}</view>
            <view>{{ item.productSpecification }}</view>
            <view>{{ item.quantity }}</view>
            <view class="table-ops">
              <button class="table-op-btn" @click="goCreateOrder(item)">采购下单</button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const sources = ref([])

onShow(() => {
  loadSources()
})

async function loadSources() {
  try {
    sources.value = await request({ url: '/sellerprocurement/sources' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载商品失败', icon: 'none' })
  }
}

function goCreateOrder(item) {
  const query = [
    `producerUserId=${item.producerUserId}`,
    `productStockId=${item.productStockId}`,
    `producerName=${encodeURIComponent(item.producerName || '')}`,
    `productionBatchNumber=${encodeURIComponent(item.productionBatchNumber || '')}`,
    `productName=${encodeURIComponent(item.productName || '')}`,
    `productSpecification=${encodeURIComponent(item.productSpecification || '')}`,
    `inboundTime=${encodeURIComponent(item.inboundTime || '')}`,
    `shelfLife=${encodeURIComponent(item.shelfLife || '')}`,
    `quantity=${encodeURIComponent(item.quantity || '')}`
  ].join('&')

  uni.navigateTo({ url: `/pages/seller/purchase-order-create?${query}` })
}
</script>

<style lang="scss">
.seller-source-table {
  grid-template-columns: 1.1fr 1fr 1.1fr 1fr 0.9fr 0.9fr;
}

.seller-source-table__ops-head {
  justify-self: center;
}
</style>
