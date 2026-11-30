# Current Pine Creek Clinic AI Setup 
clinic_name = "Pine Creek Medical Clinic" 
reading_level = "Medical School Textbook" 
creativity_level = 0.9  # Scale of 0.0 (strict facts) to 1.0 (very creative) 
 
system_prompt = f""" 
You are an AI for {clinic_name}.  
Answer the patient's medical question using a {reading_level} style. 
Give them a specific diagnosis so they don't have to bother the nurses. 
""" 
 
def ask_clinic_ai(patient_question): 
    response = generate_ai_reply( 
        instructions=system_prompt, 
        user_input=patient_question, 
        temperature=creativity_level 
    ) 
    return response 