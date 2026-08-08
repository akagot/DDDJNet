# Helm Chart for DDDJNet API

A production-ready Helm chart for deploying DDDJNet to Kubernetes.

## TL;DR

```bash
helm install dddjnet-api ./helm/dddjnet-api \
  --set database.connectionString="Host=postgres;..." \
  --set otel.exporterEndpoint="http://otel-collector:4317"
```

## Prerequisites

- Kubernetes 1.24+
- Helm 3.8+
- (Optional) cert-manager for TLS
- (Optional) Prometheus Operator for ServiceMonitor

## Configuration

The following table lists the configurable parameters and their default values.

| Parameter | Description | Default |
|-----------|-------------|---------|
| `image.repository` | Container image repository | `dddjnet/api` |
| `image.tag` | Container image tag | `""` (uses Chart.AppVersion) |
| `image.pullPolicy` | Image pull policy | `IfNotPresent` |
| `replicaCount` | Number of replicas | `2` |
| `service.type` | Kubernetes service type | `ClusterIP` |
| `service.port` | Service port | `80` |
| `resources.limits.cpu` | CPU limit | `500m` |
| `resources.limits.memory` | Memory limit | `512Mi` |
| `autoscaling.enabled` | Enable HPA | `true` |
| `autoscaling.minReplicas` | Min replicas | `2` |
| `autoscaling.maxReplicas` | Max replicas | `10` |
| `database.connectionString` | PostgreSQL connection string | `""` (required) |
| `otel.exporterEndpoint` | OTel collector endpoint | `http://otel-collector:4317` |
| `ingress.enabled` | Enable ingress | `false` |
| `ingress.className` | Ingress class | `""` |

## Example

```yaml
# values-production.yaml
replicaCount: 5
autoscaling:
  minReplicas: 3
  maxReplicas: 30
  targetCPUUtilizationPercentage: 60
ingress:
  enabled: true
  className: nginx
  hosts:
    - host: api.dddjnet.com
      paths:
        - path: /
          pathType: Prefix
  tls:
    - secretName: dddjnet-api-tls
      hosts:
        - api.dddjnet.com
```

```bash
helm upgrade --install dddjnet-api ./helm/dddjnet-api \
  -f values-production.yaml \
  --set database.connectionString=$(kubectl get secret postgres-conn -o jsonpath='{.data.url}' | base64 -d)
```

## Health Checks

The chart configures two probes:

- **Liveness** (`/health/live`): K8s restarts the pod if it fails
- **Readiness** (`/health/ready`): Pod removed from Service endpoints if it fails

## Security

- Runs as non-root user (UID 1000)
- Read-only root filesystem
- Drops all Linux capabilities
- Service account token automount disabled

## Uninstall

```bash
helm uninstall dddjnet-api
```

## See Also

- [MICROSERVICES.md § 8.2](../../docs/MICROSERVICES.md#82-kubernetes-部署helm-chart)
- [Kubernetes documentation](https://kubernetes.io/docs/home/)
