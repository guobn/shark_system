<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">溯源查询</view>
      </view>

      <view class="table-toolbar">
        <view class="table-filters">
          <text class="table-label">生产批次检索</text>
          <input v-model="batchNumber" class="table-input trace-input" placeholder="请输入生产批次号" />
          <button class="table-btn table-btn--primary" @click="loadTrace">查询</button>
        </view>
      </view>

      <view v-if="traceData.queryBatchNumber" class="card">
        <view class="card-title">当前查询批次</view>
        <view class="strong-text">{{ traceData.queryBatchNumber }}</view>
      </view>

      <view v-if="traceData.product" class="card">
        <view class="card-title">成品信息</view>
        <view class="info-grid">
          <view class="row">生产批次号：{{ traceData.product.productionBatchNumber }}</view>
          <view class="row">生产商：{{ traceData.product.producerAccount }}</view>
          <view class="row">产品名称：{{ traceData.product.productName }}</view>
          <view class="row">规格：{{ traceData.product.productSpecification }}</view>
          <view class="row">状态：{{ getProductStatusText(traceData.product.status) }}</view>
          <view class="row">加工流程：{{ traceData.product.processFlow || '-' }}</view>
          <view class="row">生产环境：{{ traceData.product.productionEnvironment || '-' }}</view>
          <view class="row">保质期：{{ traceData.product.shelfLife || '-' }}</view>
          <view class="row">质检报告：{{ traceData.product.qualityInspectionReport || '-' }}</view>
        </view>
      </view>

      <view v-if="productRawMaterials.length" class="card">
        <view class="card-title">原料批次明细</view>
        <view class="table-panel">
          <view class="table-head raw-material-trace-table">
            <view>原料批次</view>
            <view>原料名称</view>
            <view>使用说明</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-for="item in productRawMaterials" :key="item.batchNumber" class="table-row raw-material-trace-table">
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view>{{ item.name || '-' }}</view>
            <view>{{ item.usageDescription || '-' }}</view>
            <view class="table-ops table-ops--single">
              <button class="table-op-btn table-op-btn--primary" @click="openRawMaterialTrace(item)">详情</button>
            </view>
          </view>
        </view>
      </view>

      <view v-if="productSalesOrders.length" class="card">
        <view class="card-title">成品销售流转</view>
        <view v-for="item in productSalesOrders" :key="item.id" class="sub-card">
          <view class="row">订单号：{{ item.orderNumber }}</view>
          <view class="row">销售商：{{ item.sellerAccount }}</view>
          <view class="row">数量：{{ item.orderQuantity }}</view>
          <view class="row">状态：{{ getSalesOrderStatusText(item.status) }}</view>
          <view v-if="item.shipment" class="row">物流：{{ item.shipment.logisticsNumber }} / {{ getShipmentStatusText(item.shipment.status) }}</view>
          <view v-for="consumer in item.consumerOrders" :key="consumer.id" class="row">
            消费者订单：{{ consumer.orderNumber }} / {{ consumer.consumerAccount }} / {{ getConsumerOrderStatusText(consumer.status) }}
          </view>
          <view v-for="consumer in item.consumerOrders.filter((x) => x.shipment)" :key="`${consumer.id}-shipment`" class="row">
            末端物流：{{ consumer.shipment.logisticsNumber }} / {{ getShipmentStatusText(consumer.shipment.status) }}
          </view>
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
import { computed, reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getProductStatusText } from '../../utils/product'
import { getSalesOrderStatusText, getConsumerOrderStatusText } from '../../utils/sales'
import { getShipmentStatusText } from '../../utils/shipment'

const batchNumber = ref('')
const traceData = reactive({
  queryBatchNumber: '',
  rawMaterial: null,
  product: null,
  timeline: []
})

const productRawMaterials = computed(() => traceData.product?.rawMaterials || [])
const productSalesOrders = computed(() => traceData.product?.salesOrders || [])
const traceTimeline = computed(() => (Array.isArray(traceData.timeline) ? traceData.timeline : []))

async function loadTrace() {
  if (!batchNumber.value.trim()) {
    uni.showToast({ title: '请输入生产批次号', icon: 'none' })
    return
  }

  try {
    const result = await request({ url: `/trace?batchNumber=${encodeURIComponent(batchNumber.value.trim())}` })
    Object.assign(traceData, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '溯源查询失败', icon: 'none' })
  }
}

function openRawMaterialTrace(item) {
  uni.navigateTo({
    url: `/pages/consumer/raw-material-trace?batchNumber=${encodeURIComponent(item.batchNumber || '')}`
  })
}

function formatDate(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}
</script>

<style lang="scss">
.trace-input {
  width: 420rpx;
}

.raw-material-trace-table {
  grid-template-columns: 1.1fr 1fr 1.2fr 0.8fr;
}

.ops-head {
  justify-self: center;
}

.table-ops--single {
  justify-content: center;
  width: fit-content;
  justify-self: center;
}

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}
</style>
