C# 9 introduces records, a new reference type that you can create instead of classes. 
You can generate  record types with immutable properties that has init only properties.

Record type can be generated using an option `-R (upper case)` or `--record` 
Also, to set properties immutable use
 `-I (upper case)` or `--init-only` 

### Example
```
o2pgen -r https://services.odata.org/TripPinRESTierService -I -R -v
```
Or
```
o2pgen -r https://services.odata.org/TripPinRESTierService --record --init-only

```

**Note:** New feature in V5.0.0