import math
import os

def parse_pdb(filename):
    residues = {}
    
    with open(filename, 'r') as file:
        for line in file:
            if line.startswith('ATOM') or line.startswith('HETATM'):
                atom_name = line[12:16].strip()
                res_name = line[17:20].strip()
                chain = line[21].strip()
                res_id = int(line[22:26].strip())
                x = float(line[30:38].strip())
                y = float(line[38:46].strip())
                z = float(line[46:54].strip())
                
                atom_info = {
                    'atom_name': atom_name,
                    'res_name': res_name,
                    'chain': chain,
                    'res_id': res_id,
                    'x': x, 'y': y, 'z': z
                }
                
                res_key = (res_id, chain)
                if res_key not in residues:
                    residues[res_key] = []
                residues[res_key].append(atom_info)
    
    return residues

def calculate_distance(atom1, atom2): #"odl eukl między atomami 
    dx = atom1['x'] - atom2['x']
    dy = atom1['y'] - atom2['y']
    dz = atom1['z'] - atom2['z']
    return math.sqrt(dx*dx + dy*dy + dz*dz)

def find_atom(residue_atoms, atom_name): #szukanie atomu
    for atom in residue_atoms:
        if atom['atom_name'] == atom_name:
            return atom
    return None

def check_pair_criteria(res1_atoms, res2_atoms, criteria): #kryt odleg
    for atom1_name, atom2_name, min_dist, max_dist in criteria:
        atom1 = find_atom(res1_atoms, atom1_name)
        atom2 = find_atom(res2_atoms, atom2_name)
        
        if atom1 and atom2:
            distance = calculate_distance(atom1, atom2)
            if not (min_dist <= distance <= max_dist):
                return False
        else:
            return False
    return True

def find_all_pairs(residues): #wszystkie pary
    #kryt odl
    gc_criteria = [
        ('N1', 'N3', 2.67, 3.19),
        ('N2', 'O2', 2.44, 3.20),
        ('O6', 'N4', 2.61, 3.31)
    ]
    
    au_criteria = [
        ('N1', 'N3', 2.53, 3.30),
        ('N6', 'O4', 2.57, 3.47)
    ]
    
    gu_criteria = [
        ('N1', 'O2', 2.29, 3.48),
        ('O6', 'N3', 2.39, 3.48)
    ]
    
    pairs = []
    residue_keys = list(residues.keys())
    
    for i, res1_key in enumerate(residue_keys):
        for j, res2_key in enumerate(residue_keys):
            if i >= j:
                continue
                
            res1_atoms = residues[res1_key]
            res2_atoms = residues[res2_key]
            res1_name = res1_atoms[0]['res_name']
            res2_name = res2_atoms[0]['res_name']
            res1_id, res1_chain = res1_key
            res2_id, res2_chain = res2_key
            
            #G-C
            if res1_name == 'G' and res2_name == 'C':
                if check_pair_criteria(res1_atoms, res2_atoms, gc_criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
            
            #C-G
            elif res1_name == 'C' and res2_name == 'G':
                criteria = [(atom2, atom1, min_d, max_d) for atom1, atom2, min_d, max_d in gc_criteria]
                if check_pair_criteria(res1_atoms, res2_atoms, criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
            
            #A-U
            elif res1_name == 'A' and res2_name == 'U':
                if check_pair_criteria(res1_atoms, res2_atoms, au_criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
            
            #U-A
            elif res1_name == 'U' and res2_name == 'A':
                criteria = [(atom2, atom1, min_d, max_d) for atom1, atom2, min_d, max_d in au_criteria]
                if check_pair_criteria(res1_atoms, res2_atoms, criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
            
            #G-U
            elif res1_name == 'G' and res2_name == 'U':
                if check_pair_criteria(res1_atoms, res2_atoms, gu_criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
            
            #U-G
            elif res1_name == 'U' and res2_name == 'G':
                criteria = [(atom2, atom1, min_d, max_d) for atom1, atom2, min_d, max_d in gu_criteria]
                if check_pair_criteria(res1_atoms, res2_atoms, criteria):
                    pairs.append((res1_chain, res1_name, res1_id, res2_chain, res2_name, res2_id))
    
    return pairs

#sciezki
input_dir = r"C:\Users\karol\Desktop\Studia\Bioinformatyka strukturalna RNA\lab4\rp"
output_dir = r"C:\Users\karol\Desktop\Studia\Bioinformatyka strukturalna RNA\lab4\rp\wyniki"

os.makedirs(output_dir, exist_ok=True)

pdb_files = [f for f in os.listdir(input_dir) if f.lower().endswith('.pdb')]

for pdb_file in pdb_files:
    pdb_path = os.path.join(input_dir, pdb_file)
    
    residues = parse_pdb(pdb_path)
    
    pairs = find_all_pairs(residues)
    
    output_filename = os.path.splitext(pdb_file)[0] + "_wyniki.txt"
    output_path = os.path.join(output_dir, output_filename)
    
    with open(output_path, 'w') as f:
        for pair in sorted(pairs, key=lambda x: (x[0], x[2])):
            f.write(f"{pair[0]}:{pair[1]}{pair[2]} - {pair[3]}:{pair[4]}{pair[5]}\n")
    
    