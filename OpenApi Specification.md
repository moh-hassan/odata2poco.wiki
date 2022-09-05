The OpenAPI Specification (OAS) defines a standard, language-agnostic interface to RESTful APIs which allows both humans and computers to discover and understand the capabilities of the service without access to source code [more info](https://swagger.io/specification/).

OpenApi specification can be generated using the open `O (uppcase)` or `--open-api <filename>`

Filename can be json format with extension ".json' or yaml/yml format. e.g. `swagger.json` / `swagger.yaml`

### Example
```
o2pgen -r https://services.odata.org/TripPinRESTierService -O swagger.json -v
```
Or
```
o2pgen -r https://services.odata.org/TripPinRESTierService --open-api swagger.json

```
Only files with extenson .json /.yaml/yml are allowed.

**Note:** New feature in V5.0.0
