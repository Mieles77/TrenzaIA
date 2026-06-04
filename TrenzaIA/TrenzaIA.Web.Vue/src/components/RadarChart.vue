<template>
  <div class="radar-container" ref="container">
    <svg :viewBox="`0 0 ${size} ${size}`" class="radar-svg">
      <!-- Background polygons (Grid) -->
      <polygon 
        v-for="level in gridLevels" 
        :key="'grid-' + level"
        :points="getPolygonPoints(level / gridLevels)"
        class="radar-grid"
      />
      
      <!-- Axis lines -->
      <line 
        v-for="(point, i) in maxPoints" 
        :key="'axis-' + i"
        :x1="center" 
        :y1="center" 
        :x2="point.x" 
        :y2="point.y"
        class="radar-axis"
      />

      <!-- Data polygon -->
      <polygon 
        :points="dataPointsString"
        class="radar-data-area"
      />
      
      <!-- Data points -->
      <circle 
        v-for="(point, i) in dataPoints" 
        :key="'point-' + i"
        :cx="point.x" 
        :cy="point.y" 
        r="4"
        class="radar-data-point"
      />

      <!-- Labels -->
      <text 
        v-for="(label, i) in labels" 
        :key="'label-' + i"
        :x="label.x" 
        :y="label.y"
        :text-anchor="label.anchor"
        :alignment-baseline="label.baseline"
        class="radar-label"
      >
        {{ label.text }}
      </text>
    </svg>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  items: {
    type: Array,
    required: true
  },
  size: {
    type: Number,
    default: 320
  }
})

const center = computed(() => props.size / 2)
const radius = computed(() => (props.size / 2) * 0.7) // Leave room for labels
const gridLevels = 5

// Extract data
// the items come as { nombreSubtema, porcentajeDesventaja }
const chartData = computed(() => {
  return props.items.map(item => ({
    label: item.nombreSubtema || item.materia || 'Tema',
    // We expect a value between 0 and 1, or 0 and 100
    value: item.porcentajeDesventaja > 1 ? item.porcentajeDesventaja / 100 : item.porcentajeDesventaja || 0
  }))
})

const numPoints = computed(() => Math.max(3, chartData.value.length))

function getPointCoordinates(value, index) {
  const angle = (Math.PI * 2 * index) / numPoints.value - Math.PI / 2
  const r = radius.value * value
  return {
    x: center.value + r * Math.cos(angle),
    y: center.value + r * Math.sin(angle)
  }
}

// Generate the background grid points
function getPolygonPoints(scale) {
  let points = ''
  for (let i = 0; i < numPoints.value; i++) {
    const pt = getPointCoordinates(scale, i)
    points += `${pt.x},${pt.y} `
  }
  return points.trim()
}

// Max points for axis and labels
const maxPoints = computed(() => {
  const pts = []
  for (let i = 0; i < numPoints.value; i++) {
    pts.push(getPointCoordinates(1, i))
  }
  return pts
})

// The actual data points
const dataPoints = computed(() => {
  return chartData.value.map((d, i) => getPointCoordinates(d.value, i))
})

const dataPointsString = computed(() => {
  return dataPoints.value.map(p => `${p.x},${p.y}`).join(' ')
})

// Labels positioning
const labels = computed(() => {
  return chartData.value.map((d, i) => {
    // Put label slightly further out than max radius
    const pt = getPointCoordinates(1.2, i)
    
    // Determine text anchor based on x position relative to center
    let anchor = 'middle'
    if (Math.abs(pt.x - center.value) > 10) {
      anchor = pt.x > center.value ? 'start' : 'end'
    }
    
    let baseline = 'middle'
    if (Math.abs(pt.y - center.value) > 10) {
      baseline = pt.y > center.value ? 'hanging' : 'baseline'
    }

    // truncate long text
    const text = d.label.length > 15 ? d.label.substring(0, 15) + '...' : d.label

    return {
      x: pt.x,
      y: pt.y,
      text,
      anchor,
      baseline
    }
  })
})
</script>

<style scoped>
.radar-container {
  width: 100%;
  max-width: 400px;
  margin: 0 auto;
  aspect-ratio: 1 / 1;
}

.radar-svg {
  width: 100%;
  height: 100%;
  overflow: visible;
}

.radar-grid {
  fill: var(--accent-primary-soft);
  stroke: var(--border-focus);
  stroke-width: 1;
  opacity: 0.3;
}

.radar-axis {
  stroke: var(--border-glass);
  stroke-width: 1;
  stroke-dasharray: 4 4;
}

.radar-data-area {
  fill: rgba(244, 63, 94, 0.2); /* Rose/Red tint for 'Desventaja' */
  stroke: var(--accent-rose);
  stroke-width: 2;
  transition: all 0.5s ease;
}

.radar-data-point {
  fill: var(--bg-secondary);
  stroke: var(--accent-rose);
  stroke-width: 2;
  transition: all 0.5s ease;
}

.radar-label {
  font-family: var(--font-body);
  font-size: 11px;
  fill: var(--text-secondary);
  font-weight: 500;
}
</style>
