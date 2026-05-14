<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">原料溯源查询</view>
      </view>

      <view v-if="traceData.queryBatchNumber" class="card">
        <view class="card-title">当前查询批次</view>
        <view class="strong-text">{{ traceData.queryBatchNumber }}</view>
      </view>

      <view v-if="traceData.rawMaterial" class="card">
        <view class="card-title">原料信息</view>
        <view class="info-grid">
          <view class="row">批次号：{{ traceData.rawMaterial.batchNumber }}</view>
          <view class="row">原料商：{{ traceData.rawMaterial.supplierAccount }}</view>
          <view class="row">名称：{{ traceData.rawMaterial.name }}</view>
          <view class="row">品种：{{ traceData.rawMaterial.variety }}</view>
          <view class="row">类别：{{ traceData.rawMaterial.category }}</view>
          <view class="row">产地：{{ traceData.rawMaterial.originPlace }}</view>
          <view class="row">状态：{{ getRawMaterialStatusText(traceData.rawMaterial.status) }}</view>
          <view class="row">农残检测报告：{{ traceData.rawMaterial.pesticideTestReport || '-' }}</view>
          <view class="row">存储条件：{{ traceData.rawMaterial.storageCondition || '-' }}</view>
          <view class="row">保质期：{{ traceData.rawMaterial.shelfLife || '-' }}</view>
          <view class="row">Data Hash：{{ traceData.rawMaterial.dataHash || '-' }}</view>
          <view class="row">Tx Hash：{{ traceData.rawMaterial.txHash || '-' }}</view>
        </view>
      </view>

      <view v-if="rawMaterialPurchaseOrders.length" class="card">
        <view class="card-title">原料采购流转</view>
        <view v-for="item in rawMaterialPurchaseOrders" :key="item.id" class="sub-card">
          <view class="row">订单号：{{ item.orderNumber }}</view>
          <view class="row">生产商：{{ item.producerAccount }}</view>
          <view class="row">数量：{{ item.orderQuantity }}</view>
          <view class="row">状态：{{ getPurchaseOrderStatusText(item.status) }}</view>
          <view v-if="item.shipment" class="row">物流：{{ item.shipment.logisticsNumber }} / {{ getShipmentStatusText(item.shipment.status) }}</view>
        </view>
      </view>

      <view v-if="traceTimeline.length" class="card">
        <view class="card-title">溯源时间线</view>
        <view v-for="(item, index) in traceTimeline" :key="`${item.stage}-${index}`" class="timeline-item">
          <view class="row">阶段：{{ item.stage }}</view>
          <view class="row">事件：{{ item.eventName }}</view>
          <view class="row">操作人：{{ item.operatorAccount || '-' }}</view>
          <view class="row">时间：{{ formatDate(item.time) }}</view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, reactive } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getRawMaterialStatusText } from '../../utils/rawMaterial'
import { getPurchaseOrderStatusText } from '../../utils/purchase'
import { getShipmentStatusText } from '../../utils/shipment'

const traceData = reactive({
  queryBatchNumber: '',
  rawMaterial: null,
  product: null,
  timeline: []
})

const rawMaterialPurchaseOrders = computed(() => traceData.rawMaterial?.purchaseOrders || [])
const traceTimeline = computed(() => (Array.isArray(traceData.timeline) ? traceData.timeline : []))

onLoad((options) => {
  const batchNumber = decodeURIComponent(options.batchNumber || '')
  loadTrace(batchNumber)
})

async function loadTrace(batchNumber) {
  if (!batchNumber) {
    uni.showToast({ title: '原料批次号不能为空', icon: 'none' })
    return
  }

  try {
    const result = await request({ url: `/trace/raw-materials/${encodeURIComponent(batchNumber)}` })
    Object.assign(traceData, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '原料溯源查询失败', icon: 'none' })
  }
}

function formatDate(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}
</script>
