{{/*
Get ASO StorageAccount AzureName. Takes a dict with "context" (root context) and "prefix" (resource-specific prefix).
Suffix is sourced from global.aso.config.azureStorageAccountSuffix. ClusterName is sourced from global.aso.config.clusterName.
*/}}
{{- define "catiinterviewer-api.storageaccountAzureName" -}}
{{- $context := .context -}}
{{- include "catiinterviewer-api.dns-safe-name" (dict "clusterName" $context.Values.global.aso.config.clusterName "prefix" .prefix "suffix" $context.Values.global.aso.config.azureStorageAccountSuffix) | trim -}}
{{- end }}

{{/*
Create a DNS-safe storage account name from prefix + suffix + clusterName:
- max 24 chars
- lowercase alphanumeric only
- clusterName is truncated if the combined name is too long
*/}}
{{- define "catiinterviewer-api.dns-safe-name" -}}
{{- $raw := printf "%s%s%s" .prefix .suffix .clusterName | lower -}}
{{- $clean := regexReplaceAll "[^a-z0-9]" $raw "" -}}
{{- if gt (len $clean) 24 -}}
  {{- $clean = substr 0 24 $clean -}}
{{- end -}}
{{- $clean -}}
{{- end -}}
