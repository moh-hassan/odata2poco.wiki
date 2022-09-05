ImMutable classes with init-only property ( c# 9 feature) can be generated using an option `-I (upper case)` or `--init-only`

### Example
```
o2pgen -r https://services.odata.org/TripPinRESTierService -I -v
```
Or
```
o2pgen -r https://services.odata.org/TripPinRESTierService --init-only

```

**Note:** New feature in V5.0.0