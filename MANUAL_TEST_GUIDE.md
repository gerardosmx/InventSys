# Manual Testing Guide - Productos CRUD

## Form Verification Summary
✓ All form elements successfully loaded and verified
✓ CSRF token properly embedded
✓ All input fields present (NumSerie, Descrip, Precio, Costo, Estado)
✓ All dropdown selects present and populated:
  - Categorías dropdown: 4 categories loaded
  - Almacenes dropdown: 9 warehouses loaded  
  - Marcas dropdown: 5 brands loaded
✓ File input for image upload present
✓ Form uses correct parameter binding prefix "producto.*"

## Test Steps

### 1. Access the Form
- Navigate to: http://localhost:5090/Admin/Productos/Actualizar
- Expected: Form loads with all dropdowns populated, blank fields for new product

### 2. Test Product Creation (Without Image)
1. Fill in the form:
   - Número de Serie: TEST-PROD-001
   - Descripción: Producto de prueba sin imagen
   - Precio: 150.00
   - Costo: 75.00
   - Categoría: Select any option
   - Almacén: Select any option
   - Marca: Select any option
   - Estado: Check (marked)
2. Leave file upload blank
3. Click Save/Guardar button
4. Expected: Redirect to Index view with success message

### 3. Verify Product in Index
- Navigate to: http://localhost:5090/Admin/Productos/Index
- Expected: 
  - Product "TEST-PROD-001" appears in table
  - All columns display correctly
  - Image column shows placeholder if no image

### 4. Test Product Creation (With Image)
1. Navigate to form again
2. Fill in the form:
   - Número de Serie: TEST-PROD-IMAGE
   - Descripción: Producto de prueba con imagen
   - Precio: 200.00
   - Costo: 100.00
   - Select dropdowns
   - Estado: Check
3. Upload an image file (.jpg, .png, .gif) - must be under 5MB
4. Click Save
5. Expected: 
   - Redirect to Index
   - Success message shows
   - Image stored in wwwroot/images/productos/

### 5. Test Image Display
- In Index view, verify image thumbnail displays for the product with image
- Expected: Image thumbnail appears (or placeholder if failed)

### 6. Test Product Update
1. Click Edit on the product created in step 2
2. Expected: Form loads with all previous values, dropdowns show selected value
3. Change some values (e.g., price, description)
4. Optionally upload a new image
5. Click Save
6. Expected: Redirect to Index with update success message

### 7. Test Product Deletion
1. In Index view, click Delete button for a test product
2. Expected: Confirmation dialog appears (SweetAlert)
3. Confirm deletion
4. Expected: 
   - Product removed from table
   - If had image, image file deleted from disk
   - Success message shows

### 8. Test API Endpoint
- Navigate to: http://localhost:5090/Admin/Productos/ObtenerTodos
- Expected: JSON response with all products including:
  - Product details (Id, NumSerie, Descrip, Precio, Costo, etc.)
  - Related entity names (CategoriaId shows "Categoría.Nombre", etc.)
  - ImagenUrl for products with images

## Key Files to Verify
- **Model Binding**: All form inputs use "producto.*" prefix
- **Database**: Products saved to database with correct relationships
- **Image Storage**: Images stored in C:\...\wwwroot\images\productos\
- **Validation**: Duplicate NumSerie validation works
- **Dropdowns**: Selected values persist on validation errors

## Logs to Check
App logs should show:
- Database queries for each operation
- Categorías/Almacenes/Marcas counts when form loads
- File operations when images uploaded/deleted

## Expected Behavior

### Create New Product
1. Form loads with empty fields, dropdowns populated
2. Submit valid form → Product saved to DB
3. Redirect to Index with "Producto creado exitosamente" message

### Update Product
1. Form loads with current values, selected dropdown options highlighted
2. Submit form → Product updated in DB
3. If new image: old image deleted, new image saved
4. Redirect to Index with "Producto actualizado exitosamente" message

### Delete Product
1. Click Delete → SweetAlert confirmation
2. Confirm → AJAX call to delete endpoint
3. Product removed from table, image deleted from disk
4. Success message shows

## Known Limitations
- File upload is optional (can create/update product without image)
- Max image size: 5MB
- Supported formats: .jpg, .jpeg, .png, .gif
- Duplicate series number detection prevents creating duplicate NumSeries
