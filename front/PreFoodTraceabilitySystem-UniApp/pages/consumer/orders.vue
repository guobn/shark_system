<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">我的订单</view>
      </view>

      <view class="table-toolbar">
        <view class="table-filters">
          <text class="table-label">订单检索</text>
          <input v-model="keyword" class="table-input" placeholder="订单号 / 商品名称" />
          <button class="table-btn table-btn--primary" @click="applyFilter">查询</button>
        </view>
        <view class="table-action-group">
          <button class="table-btn table-btn--ghost" @click="resetKeyword">清空</button>
        </view>
      </view>

      <view class="table-panel">
        <view class="table-head consumer-order-table">
          <view>序号</view>
          <view>订单号</view>
          <view>销售商</view>
          <view>商品信息</view>
          <view>数量</view>
          <view>下单时间</view>
          <view>物流状态</view>
          <view>操作</view>
        </view>

        <view v-if="displayItems.length === 0" class="table-row consumer-order-table">
          <view>-</view>
          <view class="table-cell--strong">暂无订单</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
          <view>-</view>
        </view>

        <view v-for="(item, index) in displayItems" :key="item.id" class="table-row consumer-order-table">
          <view>{{ index + 1 }}</view>
          <view class="table-cell--strong">{{ item.orderNumber }}</view>
          <view>{{ item.sellerAccount }}</view>
          <view>{{ item.productionBatchNumber }} / {{ item.productName }}</view>
          <view>{{ item.quantity }}</view>
          <view>{{ formatDate(item.createdAt) }}</view>
          <view>{{ item.shipmentStatus ? getShipmentStatusText(item.shipmentStatus) : getConsumerOrderStatusText(item.status) }}</view>
          <view class="table-ops">
            <button v-if="item.status === 3" class="table-op-btn" @click="receive(item.id)">确认收货</button>
            <button v-else class="table-op-btn" @click="previewOrder(item)">查看</button>
          </view>
        </view>
      </view>

      <view class="table-pagination">
        <view class="table-pagination-inner">
          <text>&lt;</text>
          <text class="table-pagination-current">1</text>
          <text>&gt;</text>
          <text>共 1 页</text>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getConsumerOrderStatusText } from '../../utils/sales'
import { getShipmentStatusText } from '../../utils/shipment'

const items = ref([])
const keyword = ref('')
const filterKeyword = ref('')

const displayItems = computed(() => {
  const value = filterKeyword.value.trim()
  if (!value) return items.value
  return items.value.filter((item) =>
    item.orderNumber?.includes(value) ||
    item.productName?.includes(value) ||
    item.productionBatchNumber?.includes(value))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/consumerorders' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载订单失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

async function receive(id) {
  try {
    await request({ url: `/consumerorders/${id}/receive`, method: 'POST' })
    uni.showToast({ title: '收货成功', icon: 'success' })
    loadData()
  } catch (error) {
    uni.showToast({ title: error?.message || '收货失败', icon: 'none' })
  }
}

function previewOrder(item) {
  uni.showToast({ title: item.orderNumber, icon: 'none' })
}

function formatDate(value) {
  return value ? value.replace('T', ' ').slice(0, 19) : '-'
}
</script>

<style lang="scss">
.consumer-order-table {
  grid-template-columns: 0.5fr 1.2fr 1fr 1.8fr 0.7fr 1.2fr 0.9fr 1fr;
}
</style>
