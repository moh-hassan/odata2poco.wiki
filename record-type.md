C# 9 introduces record types or just records, a new reference type that you can create instead of classes. 
You can generate  record types with immutable properties that has init only properties.

The c# 9 record type is perfect for use as data transfer objects (DTO) where immutability is valuable.
The record type is fully supported by ASP.NET core 5/6 during model binding.

Record type can be generated using an option `-R (upper case)` or `--record` 
Also, to set properties immutable use
 `-I (upper case)` or `--init-only` 

### Example
```
o2pgen -r https://services.odata.org/TripPinRESTierService -I -R -v
```
Or
```
o2pgen -r https://services.odata.org/TripPinRESTierService --record --init-only -v

```

**Note:** New feature in V5.0.0